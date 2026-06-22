# syntax=docker/dockerfile:1

# ---------- Stage 1: build the Svelte/Vite app ----------
FROM node:20-alpine AS build
WORKDIR /app

# Install dependencies first (better layer caching)
COPY package.json package-lock.json ./
RUN npm ci

# Build the static production bundle into /app/dist
COPY . .
RUN npm run build

# ---------- Stage 2: serve the static bundle with nginx ----------
FROM nginx:latest
# Reverse-proxy + static-serving config (proxies /api -> api service)
COPY nginx.conf /etc/nginx/conf.d/default.conf
# Built frontend assets
COPY --from=build /app/dist /usr/share/nginx/html
EXPOSE 80
