using AnimalTwentyOne.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

// The page itself is plain HTML and JavaScript; it calls the rules through GameApi.
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<BuildStamp>("#build");

var host = builder.Build();
await host.Services.GetRequiredService<IJSRuntime>().InvokeVoidAsync("gameReady");
await host.RunAsync();
