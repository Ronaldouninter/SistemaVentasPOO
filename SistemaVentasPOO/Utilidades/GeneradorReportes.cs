using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;

namespace SistemaVentasPOO.Utilidades
{
    public static class GeneradorReportes
    {
        public static void ExportarHTML(
            DataTable tabla,
            string titulo,
            string periodo,
            string ruta)
        {
            StringBuilder html = new StringBuilder();

            html.AppendLine("<!DOCTYPE html>");
            html.AppendLine("<html lang='es'>");
            html.AppendLine("<head>");
            html.AppendLine("<meta charset='UTF-8'>");
            html.AppendLine("<title>Reporte del Taller</title>");

            html.AppendLine(@"<style>
                body {
                    font-family: Arial, sans-serif;
                    margin: 35px;
                    color: #263238;
                }
                h1 {
                    background: #183047;
                    color: white;
                    padding: 20px;
                }
                h2 {
                    color: #183047;
                }
                table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-top: 20px;
                }
                th {
                    background: #183047;
                    color: white;
                    padding: 10px;
                }
                td {
                    border: 1px solid #cccccc;
                    padding: 10px;
                }
                tr:nth-child(even) {
                    background: #f2f2f2;
                }
                footer {
                    margin-top: 30px;
                    color: #666666;
                }
            </style>");

            html.AppendLine("</head>");
            html.AppendLine("<body>");

            html.AppendLine("<h1>TALLER MECÁNICO</h1>");

            html.AppendLine("<h2>" +
                WebUtility.HtmlEncode(titulo) + "</h2>");

            html.AppendLine("<p>Fecha de generación: " +
                DateTime.Now.ToString("dd/MM/yyyy HH:mm") +
                "</p>");

            html.AppendLine("<p>Periodo: " +
                WebUtility.HtmlEncode(periodo) + "</p>");

            html.AppendLine("<p>Generado por: " +
                WebUtility.HtmlEncode(
                    Sesion.UsuarioActual?.Nombre ?? "Sistema") +
                "</p>");

            html.AppendLine("<table>");
            html.AppendLine("<tr>");

            foreach (DataColumn columna in tabla.Columns)
            {
                html.AppendLine("<th>" +
                    WebUtility.HtmlEncode(columna.ColumnName) +
                    "</th>");
            }

            html.AppendLine("</tr>");

            foreach (DataRow fila in tabla.Rows)
            {
                html.AppendLine("<tr>");

                foreach (object valor in fila.ItemArray)
                {
                    string texto;

                    if (valor is DateTime)
                        texto = ((DateTime)valor)
                            .ToString("dd/MM/yyyy");
                    else if (valor is decimal)
                        texto = ((decimal)valor)
                            .ToString("N2");
                    else
                        texto = Convert.ToString(valor);

                    html.AppendLine("<td>" +
                        WebUtility.HtmlEncode(texto) +
                        "</td>");
                }

                html.AppendLine("</tr>");
            }

            html.AppendLine("</table>");

            html.AppendLine("<p>Total de registros: " +
                tabla.Rows.Count + "</p>");

            if (tabla.Columns.Contains("Total"))
            {
                decimal total = 0;

                foreach (DataRow fila in tabla.Rows)
                {
                    if (fila["Total"] != DBNull.Value)
                        total += Convert.ToDecimal(fila["Total"]);
                }

                html.AppendLine("<h3>Total de ventas: $" +
                    total.ToString("N2") + "</h3>");
            }

            html.AppendLine(
                "<footer>Sistema de Gestión de Taller Mecánico</footer>");

            html.AppendLine("</body>");
            html.AppendLine("</html>");

            File.WriteAllText(
                ruta, html.ToString(), Encoding.UTF8);
        }
    }
}