# VURST Plugin SDK
Experimental Unity UPM package. Each service owns an independently scheduled typed pipeline of ordered stages, each with PreHook, Action and PostHook. Host configuration can build, omit, disable and reorder stages before execution. A hook/stage failure stops this invocation and identifies the stage and phase; it does not promise rollback of driver effects. Capture devices require explicit start. In-process providers are trusted code.
Run contract checks: dotnet run --project Tests~/ContractTests/ContractTests.csproj

## License
MIT. See [LICENSE.md](LICENSE.md).
