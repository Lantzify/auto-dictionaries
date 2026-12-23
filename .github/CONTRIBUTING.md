# Contributing to Auto Dictionaries

Contributions are welcome! Found a bug or have an idea? [Create an issue](https://github.com/Lantzify/auto-dictionaries/issues). Want to fix it yourself? Here's how:

1. Fork and clone the repository
2. Create a branch from `v17/main` (`git checkout -b amazing-feature`)
3. Make your changes
4. Run the tests
5. Commit and push to your fork
6. Open a pull request against `v17/main`

Each Umbraco version has its own branch, like `v13/main`. If your fix is for an older version, use that branch instead.

## What you need

- .NET 10 SDK
- Node.js 22.17.1 or later

## Run it locally

All commands run from the root of the repository.

1. Build the client. The built files aren't in git, so the backoffice extension won't show up without this step:

   ```bash
   cd src/AutoDictionaries/Client
   npm install
   npm run build
   cd ../../..
   ```

2. Start the demo site:

   ```bash
   dotnet run --project src/AutoDictionaries.Web
   ```

3. Open https://localhost:44360/umbraco. The first time, you go through the Umbraco installer. SQLite is the easiest choice.

You find Auto Dictionaries in the **Translation** section.

Running the site can change files that are in git, like `appsettings.json` and `umbraco-package-schema.json`. Leave those out of your commit unless you meant to change them.

## Frontend

The client code is in `src/AutoDictionaries/Client/`. It's TypeScript and Lit, built with Vite. Run these from that folder:

- `npm run watch` rebuilds when you save a file. It doesn't check types.
- `npm run build` checks types and builds. Run it before you open a pull request.
- `npm run generate` updates the API client in `src/api`. Run it when you've changed an API endpoint, with the demo site running. Don't edit those files by hand.

## Tests

```bash
dotnet test src/AutoDictionaries.Tests
```

If you change how static content is found or replaced, please add a test for it.
