#
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443
#
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["MYK.Productsvc/MYK.Productsvc.csproj", "MYK.Productsvc/"]
COPY ["MYK.Productsvc/nuget.config", ""]
# 
ARG PAT
ENV PAT_KEY $PAT
RUN sed -i "s|</configuration>|<packageSourceCredentials><platform.packages><add key=\"Username\" value=\"PAT\" /><add key=\"ClearTextPassword\" value=\"${PAT}\" /></platform.packages></packageSourceCredentials></configuration>|" nuget.config
#
RUN dotnet restore "MYK.Productsvc/MYK.Productsvc.csproj" --configfile "./nuget.config"
COPY . .
#
RUN rm "nuget.config"
WORKDIR /src/MYK.Productsvc
RUN dotnet build "MYK.Productsvc.csproj" -c Release -o /app/build --no-restore
#
FROM build AS publish
RUN dotnet publish "MYK.Productsvc.csproj" -c Release -o /app/publish --no-restore
#
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Productsvc.dll"]