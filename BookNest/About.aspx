<%@ Page Title="About" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="BookNest.About" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main aria-labelledby="title">

        <section class="page-banner rounded-3">
            <h1 id="title">About BookNest</h1>
            <p class="page-banner-sub">A cosy neighbourhood bookstore &mdash; online.</p>
        </section>

        <section class="about-section" aria-labelledby="storyTitle">
            <h2 id="storyTitle">Our Story</h2>
            <p>
                BookNest began with a simple idea: reading should feel personal. We wanted a bookstore
                that helps readers discover their next favourite book without the noise of a giant
                marketplace &mdash; a quiet nest where every shelf is hand-picked.
            </p>
            <p>
                Today we bring together new releases, timeless classics, and hidden gems across every
                genre, so whether you have an hour or an entire weekend, there is always something
                worth curling up with.
            </p>
        </section>

        <section class="about-section" aria-labelledby="missionTitle">
            <h2 id="missionTitle">Our Mission</h2>
            <p>
                To connect readers with books they will love, and to make choosing those books a joy
                rather than a chore &mdash; through thoughtful curation, honest recommendations, and a
                warm, unhurried shopping experience.
            </p>
        </section>

        <section class="about-section" aria-labelledby="valuesTitle">
            <h2 id="valuesTitle">Why Shop With Us</h2>
            <div class="row g-3 g-md-4">
                <div class="col-12 col-md-4">
                    <div class="card info-card h-100">
                        <div class="card-body">
                            <h3 class="info-card-title">Hand-Picked Selection</h3>
                            <p class="mb-0">Every title on BookNest is chosen by real readers, not algorithms.
                                If it is on our shelves, we would read it ourselves.</p>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-4">
                    <div class="card info-card h-100">
                        <div class="card-body">
                            <h3 class="info-card-title">For Every Reader</h3>
                            <p class="mb-0">From picture books to literary fiction, mysteries to memoirs &mdash;
                                our categories cover the whole family and every mood.</p>
                        </div>
                    </div>
                </div>
                <div class="col-12 col-md-4">
                    <div class="card info-card h-100">
                        <div class="card-body">
                            <h3 class="info-card-title">Simple &amp; Honest</h3>
                            <p class="mb-0">Clear prices, no hidden surprises, and a checkout that stays out of
                                your way so you can get back to reading.</p>
                        </div>
                    </div>
                </div>
            </div>
        </section>

        <section class="about-section text-center" aria-labelledby="exploreTitle">
            <h2 id="exploreTitle" class="visually-hidden">Explore BookNest</h2>
            <p class="mb-3">Ready to find your next read?</p>
            <a href='<%: ResolveUrl("~/") %>#categories' class="btn btn-accent btn-lg me-2 mb-2">Browse Categories</a>
            <a href='<%: ResolveUrl("~/") %>#featured' class="btn btn-outline-primary btn-lg mb-2">Featured Books</a>
        </section>

    </main>
</asp:Content>
