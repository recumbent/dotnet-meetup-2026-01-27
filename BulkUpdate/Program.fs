open System
open Falco
open Falco.Htmx
open Falco.Markup
open Falco.Routing
open Microsoft.AspNetCore.Builder
open Microsoft.Extensions.Configuration
open Microsoft.Extensions.Hosting
open MongoDB.Driver
open MongoDB.Driver.Core.Extensions.DiagnosticSources

open KeepItSimple

module View =
    let renderNodes nodes =
        let sb = new System.Text.StringBuilder()

        nodes
        |> List.map (fun node -> renderHtml node)
        |> List.iter (fun s -> sb.Append(s) |> ignore)
        sb.ToString()

    let dropDownList name items =
        _select
            [
                _id_ name
                _name_ name
            ]
            (items
             |> List.map (fun item -> _option [ _value_ item ] [ _text item ]))

    let head () =
        _head
            []
            [
                _script [ _src_ HtmxScript.cdnSrc ] []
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
        _div
            [ _class_ "data-row" ]
            [
                _input
                    [
                        _type_ "checkbox"
                        _name_ $"product_{product.Id}"
                        _value_ $"{product.Id}"
                        _class_ "item-checkbox"
                    ]
                _img
                    [
                        _src_ product.ImageUrl
                        _alt_ "Product Image"
                        _class_ "data-image"
                    ]
                _div
                    [ _class_ "data-details" ]
                    [
                        _div [ _class_ "name" ] [ _text product.Name ] // 0, 0
                        _div [ _class_ "team" ] [ _text $"Team: {product.Team}" ] // 0, 1
                        _div [ _class_ "colour" ] [ _text $"Colour: {product.Colour}" ] // 0, 2
                    ]
            ]

    let productList products =
        (products |> List.map productRow)

    let nextPageLink page =
        _button
            [
                Hx.get $"/page/{page}"
                Hx.targetThis
                Hx.swapOuterHtml
                _typeButton_
            ]
            [ _text $"Load more {page}" ]

    let updateField fieldName items =
        _div
            [ _class_ "" ]
            [
                dropDownList fieldName items
                _button
                    [
                        Hx.post $"/update-{fieldName}"
                        Hx.targetCss "#update-form"
                        Hx.swapOuterHtml
                        Hx.confirm $"Update the {fieldName} for the selected products?"
                        _typeButton_
                    ]
                    [ _text $"Update {fieldName}" ]
            ]

    let productPage page products =
        let productList = productList products
        let content = productList @ [ (nextPageLink (page + 1)) ]

        let updateElements = 
            [
                updateField "team" KeepItSimple.Data.teams
                _hr []
                updateField "colour" KeepItSimple.Data.colours
                _hr []
            ]

        let form =
            _form
                [ _id_ "update-form" ]
                (updateElements @ content)

        form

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
        let content =
            View.productList products
            @
            [
                View.nextPageLink (page + 1)
            ]
                
        Response.ofHtmlString (View.renderNodes content) ctx

let updateHandler db field updateFunction : HttpHandler =
    fun ctx ->
        task {
            let! f = Request.getForm ctx

            let target = f.GetString field

            let kv = f.AsKeyValues()
            let productsToUpdate = kv |> List.filter (fun (key, _) -> key.StartsWith("product"))
            let ids = productsToUpdate |> List.map (fun (_, v) -> v.AsString())

            do! updateFunction db target ids

            // Reload first page after update
            let products = ProductCollection.loadPage db "" 1
            let form = View.productPage 1 products
            return Response.ofHtml form ctx
        }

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
        post "/update-team" (updateHandler database "team" ProductCollection.updateTeam)
        post "/update-colour" (updateHandler database "colour" ProductCollection.updateColour)
    ]

wapp
    .UseRouting()
    .Use(StaticFileExtensions.UseStaticFiles)
    .UseFalco(endpoints)
    .Run(Response.ofPlainText "Not found")
