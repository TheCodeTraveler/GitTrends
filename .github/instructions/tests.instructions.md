---
description: 'Unit tests: structure, cultures, NUnit on Microsoft.Testing.Platform, and flaky tests'
applyTo: '**/*.cs'
---

# Tests

## Rules that are broken most often

### Every change comes with tests
<!-- since 2026-11-13 -->
Every change to logic or public API comes with tests. A new or changed feature also gets a sample page, if the repo has a sample app. If you leave something out, the pull request says why. What a unit test can check belongs in the unit tests.

Why: tests prove the behavior, and a sample shows other developers what changed.

### Mark Arrange, Act and Assert
<!-- since 2026-12-12 -->
Mark the three parts of every test with the comments `// Arrange`, `// Act` and `// Assert`, in that order. With nothing to arrange, keep the other two. When acting and asserting take turns, label each step. When the act runs inside the assertion, write `// Act & Assert`. These comments are wanted: don't remove them as comments that only say what the code does.

### Test cultures
<!-- since 2026-11-07 -->
Every API that takes a culture has tests for Turkish (`tr-TR`), for Azerbaijani (`az-Latn-AZ`) where casing matters, and for a culture with a comma decimal.

- Test with a culture that you pass in, and with the current culture set. NUnit restores `CurrentCulture` and `CurrentUICulture` after each test, so a test can set them without cleaning up. `[SetCulture]` and `[SetUICulture]` set them for a whole test or class.
- Cover `i`, `I`, `ı` and `İ`, decimals, thousands, percent and dates.
- Never weaken an assertion so that a culture passes.
- Before you push a change to strings, numbers or cultures, run the whole suite once under Turkish.
- Add more cultures when the code touches what they do differently: `de-DE` (comma decimal), `sv-SE` and `nb-NO` (their own minus sign), `ar-SA` (other separators and calendar), `fr-CH` (number separators), `th-TH` (Buddhist calendar).

Why: Turkish finds the most culture bugs.

```csharp
[TestCase("tr-TR")]
[TestCase("de-DE")]
public void ToKey_AnyCulture_ReturnsInvariantUpperCase(string cultureName)
{
	// Arrange
	CultureInfo.CurrentCulture = new CultureInfo(cultureName);

	// Act
	var key = Keys.ToKey("title");

	// Assert
	Assert.That(key, Is.EqualTo("TITLE"));
}
```

### Fix flaky tests, don't hide them
<!-- since 2026-11-15 -->
Find and prove the cause of a flaky test, and fix it. Never delete, skip, weaken or retry a valid test to get a green run. An automatic retry is allowed only for a failure of the build machines or services, and every retry is shown. A failed CI run blocks a release.

Why: CI should be trustworthy, not quieter.

## Writing tests
<!-- since 2026-12-26 -->

- Write unit tests with NUnit. Don't add a third-party assertion library. Keep tests independent of each other.
- A test's name states the behavior that it checks and the result that it expects: `EmptyCart_Checkout_ReturnsValidationError`.
- Name a test file after the class that it tests.
- Use `[TestCase]` or `[TestCaseSource]` instead of copies of a test.
- Write assertions as `Assert.That(actual, Is.EqualTo(expected))`.
- Optional: add a benchmark when a change can affect speed.
- To prove that a method throws before it returns its task, discard the task inside `Assert.Throws`. `Assert.ThrowsAsync` can't tell an exception at the call from a task that failed later. This is the one place where discarding a task and writing `null!` are right:

```csharp
// Act & Assert
Assert.Throws<ArgumentNullException>(() => { _ = Keys.Load(null!); });
```

## When a new test fails
<!-- since 2026-11-13 -->
When a new test proves a bug in the product, fix the bug in the same pull request and keep the test. When the test's expectation was wrong, fix the test and show the evidence. Skip a test only for a limit of the platform or framework, and give the reason. A change in design or behavior goes to a maintainer first.

Why: a pull request full of skipped or failing tests can't be merged.

## Setting up and running tests

A test project's name ends in `.UnitTests`, for example `MyApp.UnitTests` for `MyApp`. The build then makes it an executable, and lets it use the internal members of `MyApp`. When `MyApp` is signed, set its `PublicKey` property too, or write its own `InternalsVisibleTo`. The test project's file lists these packages. Their versions are in `Directory.Packages.props`.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>$(NetVersion)</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="NUnit" />
    <PackageReference Include="NUnit.Analyzers" />
    <PackageReference Include="NUnit3TestAdapter" />
    <PackageReference Include="Microsoft.Testing.Extensions.CodeCoverage" />
    <PackageReference Include="Microsoft.Testing.Extensions.TrxReport" />
  </ItemGroup>
  <ItemGroup>
    <ProjectReference Include="..\MyApp\MyApp.csproj" />
  </ItemGroup>
  <ItemGroup>
    <Using Include="NUnit.Framework" />
  </ItemGroup>
</Project>
```

If the test project fails with CS0121 in generated code, a source generator writes the same internal types into `MyApp` and into its tests. Keep that generator out of the test project:

```xml
  <Target Name="RemoveGenerators" BeforeTargets="CoreCompile">
    <ItemGroup>
      <Analyzer Remove="@(Analyzer)" Condition="'%(Analyzer.NuGetPackageId)' == 'Some.Package'" />
    </ItemGroup>
  </Target>
```

Run the tests from the folder of the solution:

```shell
dotnet test
```

`global.json` selects Microsoft.Testing.Platform, so every test project in the repo has to run on it.

A unit test project can't reference a .NET MAUI app that targets only platforms. Test a class library that the app uses, or [add a plain .NET target to the app](https://learn.microsoft.com/dotnet/maui/deployment/unit-testing#configure-a-net-maui-app-project-for-unit-testing).

When the solution also has a .NET MAUI app, `dotnet test` can stop and ask for a device. Run one test project then: `dotnet test --project src/MyApp.UnitTests`.

To run the whole suite under Turkish on macOS or Linux:

```shell
LANG=tr_TR.UTF-8 LC_ALL=tr_TR.UTF-8 dotnet test
```

Windows ignores these variables. There, use `[SetCulture("tr-TR")]`, or let CI do the Turkish run on Linux.
