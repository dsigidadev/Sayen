#!/bin/bash

git pull origin master

docker stop $(docker ps -q --filter ancestor=sayen ) || true
docker rm $(docker ps -aq --filter ancestor=sayen) || true
docker build -t sayen -f HackerSpace.Bots.Sayen.DiscordUI/Dockerfile . 
docker run --net=host -d sayen