# syntax=docker/dockerfile:1

# Stage 1: Build & Publish (.NET SDK)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for Docker layer caching
COPY src/0.SharedKernel/SharedKernel/SharedKernel.csproj src/0.SharedKernel/SharedKernel/
COPY src/1.Domain/Domain/Domain.csproj src/1.Domain/Domain/
COPY src/2.Application/Application/Application.csproj src/2.Application/Application/
COPY src/3.Persistence/Persistence/Persistence.csproj src/3.Persistence/Persistence/
COPY src/4.Infrastructure/Infrastructure/Infrastructure.csproj src/4.Infrastructure/Infrastructure/
COPY src/5.Framework/Framework/Framework.csproj src/5.Framework/Framework/
COPY src/6.API/API/API.csproj src/6.API/API/

RUN --mount=type=cache,id=daitech-nuget,target=/root/.nuget/packages \
    dotnet restore src/6.API/API/API.csproj

# Copy source code and publish
COPY src/0.SharedKernel/ src/0.SharedKernel/
COPY src/1.Domain/ src/1.Domain/
COPY src/2.Application/ src/2.Application/
COPY src/3.Persistence/ src/3.Persistence/
COPY src/4.Infrastructure/ src/4.Infrastructure/
COPY src/5.Framework/ src/5.Framework/
COPY src/6.API/ src/6.API/

RUN --mount=type=cache,id=daitech-nuget,target=/root/.nuget/packages \
    dotnet publish src/6.API/API/API.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Copy shared App_Data assets needed by SiteGeek installer/localization & DaiTech PDF invoices
COPY src/7.Presentation/Presentation/App_Data/Localization /app/publish/App_Data/Localization
COPY src/7.Presentation/Presentation/wwwroot/css/admin/fonts/FaNum /app/publish/App_Data/InvoiceAssets/fonts
COPY src/7.Presentation/Presentation/wwwroot/images/daitech-naav.png /app/publish/App_Data/InvoiceAssets/daitech-naav.png

# Stage 2: Runtime (ASP.NET Core)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish ./
RUN mkdir -p /app/App_Data/DataProtectionKeys /app/wwwroot

ENV DOTNET_ROLL_FORWARD=Major
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

EXPOSE 8080

HEALTHCHECK --interval=15s --timeout=5s --start-period=30s --retries=5 \
    CMD bash -c 'exec 3<>/dev/tcp/127.0.0.1/8080 && printf "GET /health HTTP/1.0\r\nHost: localhost\r\n\r\n" >&3 && head -n 1 <&3 | grep -q 200' || exit 1

ENTRYPOINT ["sh", "-c", "rm -f /app/App_Data/appsettings.json && exec dotnet API.dll"]
