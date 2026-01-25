open System
open Falco
open Falco.Markup
open Falco.Routing
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.Hosting
open MongoDB.Driver
open MongoDB.Driver.Core.Extensions.DiagnosticSources

open KeepItSimple

module View =
    let head () =
        _head
            []
            [
                _link
                    [
                        _href_ "/css/site.css"
                        _rel_ "stylesheet"
                    ]
                _meta
                    [
                        _name_ "viewport"
                        _content_ "width=device-width, initial-scale=1"
                    ]
            ]

    let header () =
        let timeString = DateTime.Now.ToString("HH:mm:ss")
        _header
            [
                _class_ "site-header"
                _style_ "display:flex; align-items:center; gap:12px; border-bottom:1px solid #ccc;"
            ]
            [
                _a
                    [ _href_ "/" ]
                    [
                        _img
                            [
                                _id_ "logo"
                                _class_ "site-logo"
                                _src_ "/logo.svg"
                                _alt_ "Footy Logo"
                                _style_ "height:48px; width:auto; display:block;"
                            ]
                    ]
                _div
                    [
                        _class_ "site-title"
                        _style_ "font-size:1.25rem; font-weight:700;"
                    ]
                    [ _text "Bulk Update" ]
                _div
                    [
                        _style_ "margin-left:auto;font-size:1.25rem; font-weight:700;"
                    ]
                    [ _text timeString ]
            ]

    let footer =
        _footer
            [ _class_ "footer" ]
            [
                _hr []
                _p [] [ _text $"Demo footer" ]
            ]

    let body content =
        _body
            []
            [
                header ()
                content
                footer
            ]

    let page content =
        _html
            [ _lang_ "en" ]
            [
                head ()
                body content
            ]

    let productRow product =
        _li
            []
            [ _text $"{product.Id} - {product.Name}" ]

    let productList products =
        _ul
            []
            (products |> List.map productRow)

    let nextPageLink page =
        _a
            [ _href_ $"/page/{page}" ]
            [ _text $"Next Page ({page})" ]

    let productPage page products =
        let productList = productList products
        let content =
            _div
                []
                [
                    productList
                    nextPageLink (page + 1)
                ]
        content

let rootHandler db : HttpHandler =
    fun ctx ->
        let products = ProductCollection.loadPage db "" 1
        let content = View.productPage 1 products
        Response.ofHtml (View.page content) ctx

let pageHandler db : HttpHandler =
    fun ctx ->
        let r = Request.getRoute ctx
        let page = r.GetInt "page"

        let products = ProductCollection.loadPage db "" page
        let content = View.productPage page products
        Response.ofHtml (View.page content) ctx

let builder = WebApplication.CreateBuilder()
builder.AddServiceDefaults() |> ignore

let connectionString = builder.Configuration.GetConnectionString("mongoDB")
let databaseName = "kiss_demo"

let mongoClientSettings = MongoClientSettings.FromConnectionString(connectionString)

// Set up MongoDB for Open Telemetry
let options = new InstrumentationOptions(CaptureCommandText = true)

let configurator (cb: Core.Configuration.ClusterBuilder) =
    cb.Subscribe(new DiagnosticsActivityEventSubscriber(options)) |> ignore

mongoClientSettings.ClusterConfigurator <- Action<Core.Configuration.ClusterBuilder>(configurator)

let client = new MongoClient(mongoClientSettings)

let database = client.GetDatabase(databaseName)

let wapp = builder.Build()

let endpoints =
    [
        get "/" (rootHandler database)
        get "/page/{page:int}" (pageHandler database)
    ]

wapp
    .UseRouting()
    .Use(StaticFileExtensions.UseStaticFiles)
    .UseFalco(endpoints)
    .Run(Response.ofPlainText "Not found")
