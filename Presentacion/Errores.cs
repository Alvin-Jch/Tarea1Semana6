using System;
using System.Collections.Generic;
using System.Text;

namespace Tarea1Semana6.Presentacion
{
    internal static class Errores
    {
        public static bool Ejecutar(Action accion, string? exito = null)
        {
            try
            {
                accion();
                if (exito != null)
                    MessageBox.Show(exito, "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        public static bool Confirmar(string mensaje) =>
            MessageBox.Show(mensaje, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
