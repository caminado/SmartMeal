const express = require('express');
const app = express();
app.use(express.json());

app.get('/health', (req, res) => res.json({ status: 'OK' }));

app.post('/api', (req, res) => {
  const { Command, CommandParameters } = req.body;
  
  console.log('Received:', Command, CommandParameters);
  
  if (Command === 'GetMenu') {
    res.json({
      Command: 'GetMenu',
      Success: true,
      ErrorMessage: '',
      Data: {
        MenuItems: [
          {
            Id: '5979224',
            Article: 'A1004292',
            Name: 'Каша гречневая',
            Price: 50,
            IsWeighted: false,
            FullPath: 'ПРОИЗВОДСТВО\\Гарниры',
            Barcodes: ['57890975627974236429']
          },
          {
            Id: '9084246',
            Article: 'A1004293',
            Name: 'Конфеты Коровка',
            Price: 300,
            IsWeighted: true,
            FullPath: 'ДЕСЕРТЫ\\Развес',
            Barcodes: []
          }
        ]
      }
    });
  } else if (Command === 'SendOrder') {
    res.json({
      Command: 'SendOrder',
      Success: true,
      ErrorMessage: ''
    });
  } else {
    res.status(400).json({
      Command,
      Success: false,
      ErrorMessage: `Unknown command: ${Command}`
    });
  }
});

const port = 3000;
app.listen(port, () => {
  console.log(`SmartMeal mock server running on http://localhost:${port}`);
});
