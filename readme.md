### How to install template?

1. Open terminal in template project directory
2. Execute command:
```bash
dotnet new install .
```

### How can I create a new project?

1. Open terminal in the directory where you want to create the project
2. Execute command:
```bash
dotnet new credocoretemplate -o ProjectName
```

### How can I update the template version?

1. First, you have to delete the template
   a. Open terminal in template project directory
   b. Execute command:
````bash
dotnet new uninstall .
````
2. Re-install as we did in the first paragraph

### How can I fix problem with Credo.JCS nuget
1. Execute command:
```bash
dotnet nuget add source "https://pkgs.dev.azure.com/credobank/_packaging/credobank/nuget/v3/index.json" --name CredoBank --username <USERNAME> --password <ACCESS_TOKEN> --store-password-in-clear-text
```
