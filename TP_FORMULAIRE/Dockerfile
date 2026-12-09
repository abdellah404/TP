FROM node:22-alpine
WORKDIR /app
COPY package.json ./
RUN npm install
COPY server.js routes.js stockage.js noms.json ./
COPY public ./public
RUN chown -R node:node /app
USER node
EXPOSE 3000
CMD ["node", "server.js"]
