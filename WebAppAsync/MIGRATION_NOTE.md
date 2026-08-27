# WebAppAsync - Web Forms Migration Note

## Important Notice

The **WebAppAsync** project uses **ASP.NET Web Forms**, which is **NOT supported in .NET Core, .NET 5, .NET 6, .NET 7, or .NET 8**.

Web Forms is a legacy technology that is only available in .NET Framework and has no direct migration path to modern .NET.

## Migration Options

### Option 1: Keep on .NET Framework (Easiest)
- Continue running this project on .NET Framework 4.8.1 (the latest and final version)
- .NET Framework 4.8.1 will be supported by Microsoft as long as Windows is supported
- This is the path of least resistance if the application works well

### Option 2: Rewrite Using ASP.NET Core (Recommended for New Development)
Migrate the application to one of these modern alternatives:
- **ASP.NET Core MVC** with Razor Pages
- **ASP.NET Core Blazor** (Server or WebAssembly) - closest to Web Forms development model
- **ASP.NET Core with Razor Pages** - good for form-heavy applications

**Pros:**
- Modern, cross-platform framework
- Better performance
- Active development and long-term support
- Access to latest features

**Cons:**
- Significant development effort required
- Complete rewrite of UI logic
- Different programming model

### Option 3: Use CoreWCF and Blazor United (.NET 8+)
- Blazor Server with Blazor United rendering modes
- Provides a component-based model similar to Web Forms
- Requires substantial rework but maintains similar patterns

## Current State

This project has been **left unchanged** at .NET Framework 4.5. If you choose to modernize it:

1. Analyze all ASPX pages and code-behind files
2. Identify business logic that can be extracted
3. Create equivalent views in ASP.NET Core using Razor Pages or Blazor
4. Migrate ViewState usage to modern state management
5. Replace server controls with HTML helpers or Tag Helpers

## Recommended Resources

- [ASP.NET Core migration overview](https://docs.microsoft.com/en-us/aspnet/core/migration/proper-to-2x/)
- [Blazor for ASP.NET Web Forms developers](https://docs.microsoft.com/en-us/dotnet/architecture/blazor-for-web-forms-developers/)
- [Incremental ASP.NET to ASP.NET Core migration](https://docs.microsoft.com/en-us/aspnet/core/migration/inc/overview)

## Note on the Other Projects

- **WebAPI** project has been successfully migrated to **.NET 8**
- **Mvc4Async** project has been successfully migrated to **.NET 8**

These two projects now run on modern .NET and are cross-platform compatible.
