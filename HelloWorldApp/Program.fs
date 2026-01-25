open Falco
open Falco.Markup
open Falco.Routing
open Microsoft.AspNetCore.Builder

module View =
    let page () =
        _html
            [ _lang_ "en" ]
            [ _body
                  []
                  [
                      _h1
                          []
                          [ _text "Hello World!" ]
                  ]
            ]

let rootHandler: HttpHandler = fun ctx -> Response.ofHtml (View.page ()) ctx

let endpoints = 
    [
        get "/" (rootHandler)
    ]

let wapp = WebApplication.Create()

wapp
    .UseRouting()
    .UseFalco(endpoints)
    .Run(Response.ofPlainText "Not found")
