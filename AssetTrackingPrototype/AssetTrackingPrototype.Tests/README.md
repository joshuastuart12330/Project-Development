# ScottishGlen unit tests

Extract the AssetTrackingPrototype.Tests folder alongside the .slnx file. The application project must be in the neighbouring AssetTrackingPrototype folder. In Visual Studio, right-click the solution, choose Add > Existing Project and select the test .csproj. Restore NuGet packages, rebuild and run the tests from Test Explorer with an x64 test host. Use the .NET Framework 4.7.2 targeting pack and a .NET SDK. The first package restore needs internet or a populated package cache.

The project compiles linked copies of the current application source files into the test assembly. This allows tests of internal session methods without changing their access modifiers. Edit those files only in the application project. No live employee data, configuration files, database access or window automation are used.

Expect eight core tests. A purchase date test and a sample severity label test are included when their respective validators exist in Validation. The latter tests only label filtering. These checks do not test a live online service, a packaged executable, SQL permissions or the login screen.

## Portfolio evidence

Record the commit, actual result and a screenshot of Test Explorer. For a failed test, record what happened, the change and the retest. Keep failures visible until fixed. Use fictional records for the separate manual checks.

| Manual check | Expected result | Actual result | Evidence |
|---|---|---|---|
| Compare the OS scan with PowerShell | Name, version and manufacturer match | | |
| Try to create the same installation twice | Second link refused and one row remains | | |
| Sign out of IT and sign in as a standard employee | Only that employee’s assigned records appear | | |
| Reassign an asset and refresh as its previous owner | Reassigned item disappears | | |
