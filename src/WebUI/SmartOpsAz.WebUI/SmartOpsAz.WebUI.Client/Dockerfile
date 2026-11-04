
# Stage 1: Build React + TypeScript
FROM node:22-bookworm-slim AS build

WORKDIR /app

COPY src/WebUI/SmartOpsAz.WebUI/SmartOpsAz.WebUI.Client/package.json ./
COPY src/WebUI/SmartOpsAz.WebUI/SmartOpsAz.WebUI.Client/package-lock.json ./

RUN npm ci --include=optional

COPY src/WebUI/SmartOpsAz.WebUI/SmartOpsAz.WebUI.Client/ ./

RUN npm run build

# Stage 2: Nginx runtime
FROM nginx:alpine AS runtime

COPY src/WebUI/SmartOpsAz.WebUI/SmartOpsAz.WebUI.Client/nginx.conf /etc/nginx/conf.d/default.conf

COPY --from=build /app/dist /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
