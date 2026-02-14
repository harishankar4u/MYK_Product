# Introduction 
TODO: Give a short introduction of your project. Let this section explain the objectives or the motivation behind this project. 

# Getting Started
TODO: Guide users through getting your code up and running on their own system. In this section you can talk about:
1.	Installation process
2.	Software dependencies
3.	Latest releases
4.	API references

# Build and Test
TODO: Describe and show how to build your code and run the tests. 

# Contribute
TODO: Explain how other users and developers can contribute to make your code better. 

If you want to learn more about creating good readme files then refer the following [guidelines](https://docs.microsoft.com/en-us/azure/devops/repos/git/create-a-readme?view=azure-devops). You can also seek inspiration from the below readme files:
- [ASP.NET Core](https://github.com/aspnet/Home)
- [Visual Studio Code](https://github.com/Microsoft/vscode)
- [Chakra Core](https://github.com/Microsoft/ChakraCore)

# Build and Test
Use the following table to define Environment variables in the release pipeline:


| # |Environment variable | KeyVault Reference |Actual Value|Reference|
|-|-|-|-|-|
|1.|BlobConnectionString|bh-bb-connectionstring||Base64|
|2.|CacheConnectionString|bh-redis-connectionstring||Base64|
|3.|SBConnectionString|bh-sb-connectionstring||Base64|
|4.|JwtIssuer|bh-platform-JwtIssuer||Base64|
|5.|JwtAudience|bh-platform-JwtAudience||Base64|
|6.|JwtKey|bh-platform-JwtKey||Base64|
|7.|DbConnectionString|bh-products-cdbconnectionstring||Base64|