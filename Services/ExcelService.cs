using System;
using System.Collections.Generic;
using AgenteRRHH.Models;
using ClosedXML.Excel;

namespace AgenteRRHH.Services
{
    public class ExcelService
    {
        private readonly string _path;
        public ExcelService(string path)
        {
            _path = path;
        }

        public List<Empleado> CargarEmpleados()
        {
            var lista = new List<Empleado>();
            try
            {
                using (var wb = new XLWorkbook(_path))
                {
                    var ws = wb.Worksheet(1);
                    var firstRow = true;
                    foreach (var row in ws.RowsUsed())
                    {
                        if (firstRow) { firstRow = false; continue; }

                        var emp = new Empleado
                        {
                            Nombre = row.Cell(1).GetString(),
                            Puesto = row.Cell(2).GetString(),
                            Correo = row.Cell(3).GetString(),
                            Vacaciones = row.Cell(4).GetValue<int>(),
                            Ciudad = row.Cell(5).GetString()
                        };
                        lista.Add(emp);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error leyendo Excel: {ex.Message}");
            }
            return lista;
        }
    }
}