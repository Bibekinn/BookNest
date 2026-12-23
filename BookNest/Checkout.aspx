
<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="BookNest.Checkout" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

<link rel="stylesheet"
    href="https://cdn.jsdelivr.net/npm/leaflet@1.9.4/dist/leaflet.css"
    integrity="sha256-p4NxAoJBhIIN+hmNHrzRCf9tD/miZyoHS5obTRR9BMY="
    crossorigin="anonymous" />

<div class="container py-4 bn-checkout-page">

    <h2>Checkout</h2>
    <p>Review your order and provide your delivery details.</p>

    <asp:Label ID="lblMessage" runat="server"
        EnableViewState="false"
        CssClass="d-block mb-3" />

    <asp:HiddenField ID="hfCheckoutToken" runat="server" />
    <asp:HiddenField ID="hfLatitude" runat="server" />
    <asp:HiddenField ID="hfLongitude" runat="server" />

    <asp:Panel ID="EmptyCartPanel" runat="server"
        Visible="false"
        CssClass="alert alert-info">

        Your shopping cart is empty.
        Add some books before proceeding to checkout.

        <a runat="server" href="~/Books" class="alert-link">
            Browse books
        </a>.

    </asp:Panel>

    <asp:Panel ID="CheckoutPanel" runat="server" Visible="false">

        <div class="row g-4">

            <div class="col-12 col-lg-7">
                <div class="card contact-card h-100">
                    <div class="card-body p-4">

                        <h3 class="contact-card-title">
                            Order Summary
                        </h3>

                        <asp:GridView ID="gvSummary" runat="server"
                            AutoGenerateColumns="False"
                            CssClass="table table-bordered"
                            EmptyDataText="Your shopping cart is empty.">

                            <Columns>

                                <asp:BoundField
                                    DataField="Title"
                                    HeaderText="Book Title"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="Price"
                                    HeaderText="Unit Price"
                                    DataFormatString="{0:C}"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="Quantity"
                                    HeaderText="Quantity"
                                    HtmlEncode="true" />

                                <asp:BoundField
                                    DataField="Subtotal"
                                    HeaderText="Subtotal"
                                    DataFormatString="{0:C}"
                                    HtmlEncode="true" />

                            </Columns>

                        </asp:GridView>

                        <h4 class="mb-0">
                            Total:
                            <asp:Label ID="lblTotal"
                                runat="server" Text="$0.00" />
                        </h4>

                    </div>
                </div>
            </div>

            <div class="col-12 col-lg-5">
                <div class="card contact-card">
                    <div class="card-body p-4">

                        <h3 class="contact-card-title">
                            Delivery Information
                        </h3>

                        <asp:ValidationSummary
                            ID="CheckoutValidationSummary"
                            runat="server"
                            ValidationGroup="Checkout"
                            CssClass="alert alert-danger"
                            HeaderText="Please correct the following:"
                            DisplayMode="BulletList" />

                        <!-- FULL NAME -->
                        <div class="mb-3">

                            <asp:Label ID="lblFullName"
                                runat="server"
                                AssociatedControlID="txtFullName"
                                CssClass="form-label">
                                Full Name
                            </asp:Label>

                            <asp:TextBox ID="txtFullName"
                                runat="server"
                                CssClass="form-control"
                                MaxLength="100"
                                autocomplete="name" />

                            <asp:RequiredFieldValidator
                                ID="rfvFullName"
                                runat="server"
                                ControlToValidate="txtFullName"
                                ValidationGroup="Checkout"
                                CssClass="text-danger small"
                                ErrorMessage="Please enter the recipient's full name."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                        </div>

                        <!-- PHONE NUMBER -->
                        <div class="mb-3">

                            <asp:Label ID="lblPhone"
                                runat="server"
                                AssociatedControlID="txtPhone"
                                CssClass="form-label">
                                Phone Number
                            </asp:Label>

                            <div class="input-group">

                                <asp:DropDownList
                                    ID="ddlCountryCode"
                                    runat="server"
                                    CssClass="form-select"
                                    style="max-width:145px">

                                    <asp:ListItem Value="+977"
                                        Text="Nepal +977" />

                                    <asp:ListItem Value="+1"
                                        Text="USA/CA +1" />

                                    <asp:ListItem Value="+91"
                                        Text="India +91" />

                                    <asp:ListItem Value="+44"
                                        Text="UK +44" />

                                    <asp:ListItem Value="+61"
                                        Text="Australia +61" />

                                    <asp:ListItem Value="+971"
                                        Text="UAE +971" />

                                </asp:DropDownList>

                                <asp:TextBox
                                    ID="txtPhone"
                                    runat="server"
                                    TextMode="Phone"
                                    CssClass="form-control"
                                    MaxLength="20"
                                    autocomplete="tel-national"
                                    placeholder="Enter mobile number" />

                            </div>

                            <asp:CustomValidator
                                ID="cvPhone"
                                runat="server"
                                ControlToValidate="txtPhone"
                                ValidationGroup="Checkout"
                                CssClass="text-danger small"
                                ErrorMessage="Invalid mobile number for the selected country."
                                Display="Dynamic"
                                ValidateEmptyText="true"
                                SetFocusOnError="true"
                                OnServerValidate="cvPhone_ServerValidate"
                                ClientValidationFunction="validateCheckoutPhone" />

                            <div class="form-text">
                                Enter your mobile number without the country code.
                            </div>

                        </div>

                        <!-- DELIVERY SEARCH -->
                        <div class="mb-3">

                            <label for="addressSearch" class="form-label">
                                Search Delivery Location
                            </label>

                            <div class="input-group mb-2">

                                <input type="text"
                                    id="addressSearch"
                                    class="form-control"
                                    placeholder="Search city, street or location"
                                    maxlength="150" />

                                <button type="button"
                                    id="btnSearchLocation"
                                    class="btn btn-outline-secondary">
                                    Search
                                </button>

                            </div>

                            <div id="addressSearchStatus"
                                class="form-text"
                                role="status"
                                aria-live="polite"></div>

                            <div id="addressResults"
                                class="list-group mb-2"></div>

                            <div id="deliveryMap"
                                style="height:280px;width:100%;border-radius:8px;">
                            </div>

                            <div class="form-text mt-1">
                                Search a location, click the map,
                                or drag the pin to select your delivery location.
                            </div>

                        </div>

                        <!-- DELIVERY ADDRESS -->
                        <div class="mb-3">

                            <asp:Label ID="lblAddress"
                                runat="server"
                                AssociatedControlID="txtAddress"
                                CssClass="form-label">
                                Delivery Address
                            </asp:Label>

                            <asp:TextBox
                                ID="txtAddress"
                                runat="server"
                                TextMode="MultiLine"
                                Rows="3"
                                CssClass="form-control"
                                MaxLength="255"
                                autocomplete="street-address" />

                            <asp:RequiredFieldValidator
                                ID="rfvAddress"
                                runat="server"
                                ControlToValidate="txtAddress"
                                ValidationGroup="Checkout"
                                CssClass="text-danger small"
                                ErrorMessage="Please enter a delivery address."
                                Display="Dynamic"
                                SetFocusOnError="true" />

                        </div>

                        <!-- PAYMENT -->
                        <h4 class="mt-4">Payment Method</h4>

                        <div class="border rounded-3 p-3 mb-4">
                            <strong>Cash on Delivery (COD)</strong>

                            <div class="form-text mb-0">
                                Pay with cash when your books are delivered.
                            </div>
                        </div>

                        <asp:Button
                            ID="btnPlaceOrder"
                            runat="server"
                            Text="Place Order"
                            ValidationGroup="Checkout"
                            CssClass="btn btn-accent"
                            OnClick="btnPlaceOrder_Click" />

                        <p class="form-text mt-3 mb-0">
                            By placing your order, you confirm that
                            your delivery details are correct.
                        </p>

                    </div>
                </div>
            </div>

        </div>

    </asp:Panel>

</div>

<script
    src="https://cdn.jsdelivr.net/npm/leaflet@1.9.4/dist/leaflet.js"
    integrity="sha256-20nQCchB9co0qIjJZRGuk2/Z9VM+kNiyxNV1lvTlZBo="
    crossorigin="anonymous">
</script>

<script type="text/javascript">

// PHONE NUMBER VALIDATION
function validateCheckoutPhone(sender, args) {

    var countryElement = document.getElementById(
        '<%= ddlCountryCode.ClientID %>'
    );

    if (!countryElement) {
        args.IsValid = false;
        return;
    }

    var country = countryElement.value;

    var phone = (args.Value || "")
        .replace(/[\s()\-]/g, "");

    var patterns = {
        "+977": /^9[678]\d{8}$/,
        "+1": /^[2-9]\d{2}[2-9]\d{6}$/,
        "+91": /^[6-9]\d{9}$/,
        "+44": /^(?:7\d{9}|07\d{9})$/,
        "+61": /^(?:4\d{8}|04\d{8})$/,
        "+971": /^(?:5\d{8}|05\d{8})$/
    };

    args.IsValid =
        !!patterns[country] &&
        patterns[country].test(phone);
}


// DELIVERY MAP
(function () {

    function initDeliveryMap() {

        var mapElement = document.getElementById('deliveryMap');

        if (!mapElement) {
            return;
        }

        var status =
            document.getElementById('addressSearchStatus');

        if (!window.L) {
            status.textContent =
                'Map is unavailable. You can enter your address manually.';
            return;
        }

        var latField =
            document.getElementById('<%= hfLatitude.ClientID %>');

        var lonField =
            document.getElementById('<%= hfLongitude.ClientID %>');

        var addressField =
            document.getElementById('<%= txtAddress.ClientID %>');

        var searchField =
            document.getElementById('addressSearch');

        var results =
            document.getElementById('addressResults');

        var searchButton =
            document.getElementById('btnSearchLocation');

        var map = L.map(mapElement)
            .setView([27.7172, 85.3240], 12);

        L.tileLayer(
            'https://tile.openstreetmap.org/{z}/{x}/{y}.png',
            {
                maxZoom: 19,
                attribution:
                    '&copy; OpenStreetMap contributors'
            }
        ).addTo(map);

        var marker;

        function saveCoordinates(lat, lon) {
            latField.value = lat.toFixed(6);
            lonField.value = lon.toFixed(6);
        }

        function setPin(lat, lon) {

            if (!Number.isFinite(lat) ||
                !Number.isFinite(lon)) {
                return;
            }

            if (!marker) {

                marker = L.marker(
                    [lat, lon],
                    { draggable: true }
                ).addTo(map);

                marker.on('dragend', function () {

                    var point = marker.getLatLng();

                    saveCoordinates(point.lat, point.lng);

                    status.textContent =
                        'Pin moved. Verify your delivery address below.';

                });

            } else {
                marker.setLatLng([lat, lon]);
            }

            saveCoordinates(lat, lon);
            map.setView([lat, lon], 16);
        }

        map.on('click', function (event) {

            setPin(
                event.latlng.lat,
                event.latlng.lng
            );

            status.textContent =
                'Location selected. Verify your address below.';

        });

        if (latField.value && lonField.value) {

            var savedLat = Number(latField.value);
            var savedLon = Number(lonField.value);

            if (Number.isFinite(savedLat) &&
                Number.isFinite(savedLon)) {
                setPin(savedLat, savedLon);
            }
        }

        function formatPlace(feature) {

            var p = feature.properties || {};

            return [
                p.name,
                p.street,
                p.housenumber,
                p.city,
                p.state,
                p.country
            ].filter(Boolean).join(', ');
        }

        async function searchLocation() {

            var text = searchField.value.trim();

            if (text.length < 3) {
                status.textContent =
                    'Enter at least 3 characters.';
                return;
            }

            searchButton.disabled = true;
            status.textContent = 'Searching...';
            results.textContent = '';

            try {

                var response = await fetch(
                    'https://photon.komoot.io/api/?q=' +
                    encodeURIComponent(text) +
                    '&limit=5'
                );

                if (!response.ok) {
                    throw new Error('Search failed');
                }

                var payload = await response.json();

                var found = (payload.features || [])
                    .filter(function (feature) {
                        return feature.geometry &&
                            Array.isArray(
                                feature.geometry.coordinates
                            );
                    });

                status.textContent = found.length
                    ? 'Select a result below.'
                    : 'No locations found. Try another search.';

                found.forEach(function (feature) {

                    var display =
                        formatPlace(feature) || text;

                    var button =
                        document.createElement('button');

                    button.type = 'button';

                    button.className =
                        'list-group-item list-group-item-action';

                    button.textContent = display;

                    button.addEventListener(
                        'click',
                        function () {

                            var coordinates =
                                feature.geometry.coordinates;

                            setPin(
                                Number(coordinates[1]),
                                Number(coordinates[0])
                            );

                            addressField.value =
                                display.substring(0, 255);

                            searchField.value = display;

                            results.textContent = '';

                            status.textContent =
                                'Location selected. Add house number ' +
                                'and additional details below if needed.';

                        }
                    );

                    results.appendChild(button);
                });

            } catch (error) {

                status.textContent =
                    'Search is unavailable. Enter your address ' +
                    'manually or select a point on the map.';

            } finally {
                searchButton.disabled = false;
            }
        }

        searchButton.addEventListener(
            'click',
            searchLocation
        );

        searchField.addEventListener(
            'keydown',
            function (event) {

                if (event.key === 'Enter') {
                    event.preventDefault();
                    searchLocation();
                }
            }
        );

        setTimeout(function () {
            map.invalidateSize();
        }, 200);
    }

    if (document.readyState === 'loading') {

        document.addEventListener(
            'DOMContentLoaded',
            initDeliveryMap
        );

    } else {
        initDeliveryMap();
    }

})();

</script>

</asp:Content>
