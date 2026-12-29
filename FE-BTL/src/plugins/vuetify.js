import '@mdi/font/css/materialdesignicons.css'
import 'vuetify/styles'
import { createVuetify } from 'vuetify'
import { vi } from 'vuetify/locale'

export default createVuetify({
  locale: { locale: 'vi', messages: { vi } },
  theme: {
    defaultTheme: 'light',
    themes: {
      light: { colors: { primary: '#8D5B3E', secondary: '#D7A86E' } },
    },
  },
  defaults: {
    VTextField: { variant: 'outlined', density: 'comfortable' },
    VSelect: { variant: 'outlined', density: 'comfortable' },
  },
})
