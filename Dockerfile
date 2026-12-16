FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY Blog.Web/Blog.Web.csproj Blog.Web/
RUN dotnet restore Blog.Web/Blog.Web.csproj
COPY Blog.Web/ Blog.Web/
RUN dotnet publish Blog.Web/Blog.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "Blog.Web.dll"]
