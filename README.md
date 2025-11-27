# SeleniumPracticeTests

[![CI (Selenium)](https://github.com/YashiGarg016/SeleniumPracticeTests/actions/workflows/ci-selenium.yml/badge.svg)](https://github.com/YashiGarg016/SeleniumPracticeTests/actions)

Automated, resilient UI tests for the Automation Practice Form at  
`https://app.cloudqa.io/home/AutomationPracticeForm`.

## Overview
This repository demonstrates production-oriented Selenium tests in C# (.NET) using NUnit.  
Tests validate three field types (text input, checkbox, file upload) and include a required-field validation check for the Date of Birth field.  
The test code is designed to remain stable even when element positions or common attributes change.

## Highlights
- Resilient element finding: label → following element → placeholder → aria-label → id/name fallbacks  
- HTML5 validation checks (`validationMessage`) and explicit waits instead of brittle sleeps  
- Temporary file creation/cleanup for file-upload tests  
- Selenium-ready CI workflow (GitHub Actions)

## Prerequisites
- .NET SDK (6/7/8)  
- Visual Studio 2022/2025, VS Code, or the `dotnet` CLI  
- Chrome/Edge/Firefox for local runs  
- For local UI runs: ChromeDriver/EdgeDriver on PATH or a remote Selenium endpoint  
- NuGet packages: `NUnit`, `NUnit3TestAdapter`, `Selenium.WebDriver`

## Run tests locally

### Using Visual Studio
1. Open the solution and restore NuGet packages  
2. Build the solution  
3. Open Test Explorer: **Test > Windows > Test Explorer**  
4. Run tests or individual test cases

### Using dotnet CLI
```bash
dotnet restore
dotnet test --configuration Release
```

> **Note:** Ensure a compatible driver is available locally, or set `SELENIUM_REMOTE_URL` to point to a remote Selenium server.

## CI (GitHub Actions)
A workflow is included at `.github/workflows/ci-selenium.yml`, which launches a `selenium/standalone-chrome` service and runs `dotnet test`.  
The badge at the top shows the current workflow status.

If you prefer a quicker build without browsers, you can add a simple `ci.yml` that only runs `dotnet test`.

## Project structure
- `SeleniumPracticeTests/PracticeFormTests.cs.cs` — Tests and resilient locator helpers  
- `SeleniumPracticeTests/BaseTest.cs` — WebDriver setup/teardown; uses `SELENIUM_REMOTE_URL` if provided  
- `.github/workflows/ci-selenium.yml` — CI workflow for Selenium UI tests

## Contributing / Style
- Keep tests isolated and idempotent  
- Prefer reusable helpers (resilient locators, explicit waits)  
- Avoid `Thread.Sleep`; use `WebDriverWait` or the `WaitUntil` helper  
- Keep tests readable and focused

## Troubleshooting
- Capture screenshots and HTML in `TearDown` and upload them as workflow artifacts for debugging CI failures  
- Ensure `SELENIUM_REMOTE_URL` is set if using a remote Selenium server in CI

## Contact
**Yashi Garg**  
Email: yashigarg021@gmail.com / yashigarg016@gmail.com  
LinkedIn: https://www.linkedin.com/in/yashi-garg016/
