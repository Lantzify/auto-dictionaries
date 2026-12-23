# Auto Dictionaries

Auto Dictionaries is an Umbraco package made to automate the process of replacing static content in templates and partial views with dictionary items. With built-in translation support, it streamlines the localization workflow for multilingual Umbraco websites.

![version](https://img.shields.io/nuget/v/AutoDictionaries?label=version)
[![Nuget](https://img.shields.io/nuget/dt/AutoDictionaries?color=%2346c018&logo=Nuget)](https://www.nuget.org/packages/AutoDictionaries/)
[![Umbraco](https://img.shields.io/badge/marketplace-umbraco-%233544b1#f5c1bc)](https://marketplace.umbraco.com/package/autodictionaries)

[![Unit testing](https://github.com/Lantzify/auto-dictionaries/actions/workflows/tests.yml/badge.svg)](https://github.com/Lantzify/auto-dictionaries/actions/workflows/tests.yml)
[![Release](https://github.com/Lantzify/auto-dictionaries/actions/workflows/main.yml/badge.svg)](https://github.com/Lantzify/auto-dictionaries/actions/workflows/main.yml)

## What is Auto Dictionaries

Auto Dictionaries is a backoffice extension for **Umbraco** that automates the localization process. It scans templates and partial views for static content, matches it with existing dictionary items, or creates new ones with automatic translation support.

## Features

- **Automatic Static Content Detection** - Uses regex to identify translatable content between HTML tags
- **Accessibility Support** - Detects static content in HTML attributes that are important for accessibility and user experience
- **Dictionary Item Matching** - Matches static content with existing dictionary items
- **One-Click Dictionary Generation** - Create and insert dictionary items directly into your views
- **Multi-Language Translation** - Automatically translate content into all configured Umbraco languages
- **Template & Partial View Support** - Works with both Umbraco templates and partial views
- **Preview** - See changes before applying them
- **Flexible Translation Services** - Support for DeepL and Microsoft Translator
- **Backoffice Languages** -  Contains both English and Japanese backoffice translations

After installation, the package will automatically register its services and appear in the Umbraco backoffice under the **Translation** section.

Matching static content to a dictionary item, or generating new ones, changes the view file. Users need access to both the **Translation** and **Settings** sections to do that.

> Note: Automatic translation is disabled by default. Auto Dictionaries will create dictionary items without calling any translation service unless you enable translation and provide API credentials in your `appsettings.json`.

### Accessibility Support
Auto Dictionaries also detects static content in HTML attributes that are important for accessibility and user experience, including:
- `placeholder` attributes (form input hints)
- `alt` attributes (image descriptions)
- `aria-label` attributes (screen reader labels)
- `title` attributes (tooltip text)
- `value` attributes (button text)

## How It Works

1. **Content Scanning**: Auto Dictionaries scans your views and uses regular expressions to identify static content.
2. **Dictionary Matching**: Checks if the content matches any existing dictionary item values across all languages
3. **User Action**: You can:
   - Match to existing dictionary items
   - Create new dictionary items (with or without translation)
   - Preview changes before applying
4. **View Update**: The static content is replaced with `@Umbraco.GetDictionaryValue("key")` syntax
5. **Translation** (optional): If enabled, choose **Generate and Translate** to translate new dictionary items to all configured languages

## Configuration

The package is configurable in the `AutoDictionaries` section of `appsettings.json`:

### Configuration Options

| Setting | Type | Default | Description |
|---------|------|---------|-------------|
| `Translate` | boolean | `false` | Enable/disable automatic translation feature |
| `Translator` | string | `"DeepL"` | Translation service to use (`DeepL` or `MicrosoftTranslation`, case sensitive) |
| `ApiKey` | string | `""` | API key for the selected translation service. Only needed when `Translate` is `true` |
| `ApiEndpoint` | string | `""` | API endpoint, ending with `/` (Microsoft Translator only) |
| `ApiRegion` | string | `""` | API region. Not needed for a global resource (Microsoft Translator only) |

## Translation Services

### DeepL (Default)

1. [Create a free DeepL API account](https://www.deepl.com/en/pro/change-plan?cta=apiDocsHeader#developer)
2. Get your API key
3. Configure in `appsettings.json`:

```json
{
  "AutoDictionaries": {
    "Translate": true,
    "Translator": "DeepL",
    "ApiKey": "<your DeepL API key>"
  }
}
```

### Microsoft Translator

1. Create an Azure account
2. [Create a Translator resource](https://learn.microsoft.com/en-us/azure/ai-services/Translator/create-translator-resource)
3. Get your subscription key, endpoint, and region
4. Configure in `appsettings.json`:

```json
{
  "AutoDictionaries": {
    "Translate": true,
    "Translator": "MicrosoftTranslation",
    "ApiKey": "<your subscription key>",
    "ApiEndpoint": "https://api.cognitive.microsofttranslator.com/",
    "ApiRegion": "<your region>"
  }
}
```

## Known Issues

Sometimes Auto Dictionaries may detect false positives when scanning for static content. If you encounter incorrect detection:

1. Please [create an issue](https://github.com/Lantzify/auto-dictionaries/issues) with:
   - The HTML structure causing the false positive
   - Expected vs. actual behavior
   - Screenshot (if applicable)

This helps improve the package for everyone!

## Support

If you find this package helpful, please:
- Star the repository
- Share it with others
- Report bugs and suggest features
- Consider contributing


## Screenshots

### Quick Demo
![Quick demo](assets/demo.gif)

### Overview Dashboard
![Dashboard](assets/dashboard.png)

### Generating Dictionaries
![Generate](assets/generate.gif)

### Settings Panel
![Settings](assets/settings.png)

### Edit View
![Edit view](assets/edit.png)

### Edit View 日本語
![Edit preview japanese](assets/japanese-edit.png)

### Edit Preview
![Edit preview](assets/edit-preview.png)

### Edit Translate
![Edit](assets/edit-translate.png)


