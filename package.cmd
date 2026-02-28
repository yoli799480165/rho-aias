@echo off
SET BUILD_VERSION=1.2.0
SET VERSION_SUFFIX=beta-03
SET NUGET_SOURCE=http://192.168.100.208:5555/v3/index.json
SET NUGET_KEY=7DD0E976-5BAA-4F07-9BFE-9D4A3F63613C

docker build --build-arg="VERSION_SUFFIX=%VERSION_SUFFIX%" --build-arg="BUILD_VERSION=%BUILD_VERSION%" --build-arg="NUGET_SOURCE=%NUGET_SOURCE%" --build-arg="NUGET_KEY=%NUGET_KEY%" -f docker/Dockerfile-Nuget -t chaldea/rhoaias-nuget .