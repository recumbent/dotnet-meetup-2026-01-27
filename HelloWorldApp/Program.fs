open System
open Falco
open Falco.Markup
open Falco.Routing
open Microsoft.AspNetCore.Builder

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
                    [ _text $"North East .NET {timeString}" ]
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

    let hello name =
        _h1
            []
            [ _text $"Hello {name}!" ]

let rootHandler: HttpHandler =
    fun ctx ->
        let content = View.hello "World"
        Response.ofHtml (View.page content) ctx

let nameHandler   =
    fun ctx ->
        let r = Request.getRoute ctx
        let name = r.GetString "name"

        let content = View.hello name
        Response.ofHtml (View.page content) ctx

let endpoints = 
    [
        get "/" (rootHandler)
        get "/hello/{name}" (nameHandler)
    ]

let wapp = WebApplication.Create()

wapp
    .UseRouting()
    .Use(StaticFileExtensions.UseStaticFiles)
    .UseFalco(endpoints)
    .Run(Response.ofPlainText "Not found")
