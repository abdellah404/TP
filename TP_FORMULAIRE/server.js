const express = require('express');
const routes = require('./routes');
const app = express();

app.use(express.static(__dirname + '/public'));
app.use(express.urlencoded({ extended: false }));
app.use(routes);

app.listen(3000, () => console.log('Ouvrez http://localhost:3000'));
