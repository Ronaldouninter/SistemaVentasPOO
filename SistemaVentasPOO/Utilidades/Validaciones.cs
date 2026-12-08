using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SistemaVentasPOO.Utilidades
{
    public static class Validaciones
    {
        public static void CampoObligatorio(
            string valor, string campo)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ValidacionException(
                    "El campo " + campo + " es obligatorio.");
            }
        }

        public static bool NombreValido(string nombre)
        {
            return Regex.IsMatch(
                nombre.Trim(),
                @"^\p{L}+( +\p{L}+)*$");
        }

        public static bool TelefonoValido(string telefono)
        {
            return Regex.IsMatch(
                telefono, @"^[0-9]{10}$");
        }

        public static bool CorreoValido(string correo)
        {
            return Regex.IsMatch(correo.Trim(),
                @"^[a-zA-Z0-9_%+-]+(\.[a-zA-Z0-9_%+-]+)*@[a-zA-Z0-9-]+(\.[a-zA-Z0-9-]+)*\.[a-zA-Z]{2,}$");
        }

        public static bool PlacasValidas(string placas)
        {
            return Regex.IsMatch(
                placas.Trim(),
                @"^[A-Z]{3}-[0-9]{3}$");
        }

        public static bool PrecioValido(string precio)
        {
            decimal valor;

            return Regex.IsMatch(
                precio, @"^[0-9]+(\.[0-9]{1,2})?$")
                && decimal.TryParse(
                    precio,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out valor)
                && valor >= 0
                && valor <= 99999999.99m;
        }

        public static bool StockValido(string stock)
        {
            int valor;

            return Regex.IsMatch(stock, @"^[0-9]+$")
                && int.TryParse(stock, out valor)
                && valor >= 0;
        }

        public static bool CantidadValida(string cantidad)
        {
            int valor;

            return Regex.IsMatch(cantidad, @"^[0-9]+$")
                && int.TryParse(cantidad, out valor)
                && valor > 0;
        }

        public static void ValidarNombre(string nombre)
        {
            CampoObligatorio(nombre, "Nombre");

            if (!NombreValido(nombre))
                throw new ValidacionException(
                    "El nombre solo debe contener letras.");
        }

        public static void ValidarTelefono(string telefono)
        {
            CampoObligatorio(telefono, "Teléfono");

            if (!TelefonoValido(telefono))
                throw new ValidacionException(
                    "El teléfono debe tener 10 números.\nEjemplo: 7771234567");
        }

        public static void ValidarCorreo(string correo)
        {
            CampoObligatorio(correo, "Correo");

            if (!CorreoValido(correo))
                throw new ValidacionException(
                    "El correo es incorrecto.\nEjemplo: usuario@gmail.com");
        }

        public static void ValidarPlacas(string placas)
        {
            CampoObligatorio(placas, "Placas");

            if (!PlacasValidas(placas))
                throw new ValidacionException(
                    "Las placas deben tener 3 letras, un guion y 3 números.\nEjemplo: ADD-123");
        }

        public static void ValidarPrecio(
            string precio, string campo)
        {
            CampoObligatorio(precio, campo);

            if (!PrecioValido(precio))
                throw new ValidacionException(
                    "El campo " + campo +
                    " debe contener una cantidad válida.\nEjemplo: 1500.50");
        }

        public static void ValidarStock(string stock)
        {
            CampoObligatorio(stock, "Stock");

            if (!StockValido(stock))
                throw new ValidacionException(
                    "El stock debe ser un número entero no negativo.");
        }

        public static void ValidarCantidad(string cantidad)
        {
            CampoObligatorio(cantidad, "Cantidad");

            if (!CantidadValida(cantidad))
                throw new ValidacionException(
                    "La cantidad debe ser un número entero mayor a cero.");
        }

        public static void ValidarCombo(
            ComboBox combo, string campo)
        {
            if (combo.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(combo.Text))
            {
                throw new ValidacionException(
                    "Debes seleccionar " + campo + ".");
            }
        }

        public static void SoloLetras(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != ' ')
            {
                e.Handled = true;
            }
        }

        public static void SoloNumeros(
            object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                (e.KeyChar < '0' || e.KeyChar > '9'))
            {
                e.Handled = true;
            }
        }

        public static void SoloDecimales(
            object sender, KeyPressEventArgs e)
        {
            TextBox caja = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar >= '0' && e.KeyChar <= '9')
                return;

            if (e.KeyChar == '.' && caja != null)
            {
                string texto = caja.Text.Remove(
                    caja.SelectionStart,
                    caja.SelectionLength);

                if (!texto.Contains("."))
                    return;
            }

            e.Handled = true;
        }

        public static void SoloCorreo(
            object sender, KeyPressEventArgs e)
        {
            TextBox caja = sender as TextBox;

            if (char.IsControl(e.KeyChar))
                return;

            if (e.KeyChar == '@' && caja != null)
            {
                string texto = caja.Text.Remove(
                    caja.SelectionStart,
                    caja.SelectionLength);

                e.Handled = texto.Contains("@");
                return;
            }

            if (!char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != '.' &&
                e.KeyChar != '_' &&
                e.KeyChar != '-' &&
                e.KeyChar != '+' &&
                e.KeyChar != '%')
            {
                e.Handled = true;
            }
        }
    }
}