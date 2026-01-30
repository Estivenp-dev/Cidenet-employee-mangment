using Cidenet.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cidenet.Application.Helpers
{
    //Clase generadora de emails
    public static class GeneradorEmail
    {
        //Genera un email base según el nombre, apellido y país
        public static string GeneradorBaseEmail(
            string primerNombre,
            string primerApellido,
            Pais pais)
        {//Genera el dominio según el país
            string dominio = pais==Pais.Colombia
                ? "cidenet.com.co"
                : "cidenet.com.us";
            
            string NombreLimpio=TextoNormalizado(primerNombre);
            string ApellidoLimpio = TextoNormalizado(primerApellido);

            string email =
                $"{NombreLimpio}.{ApellidoLimpio}@{dominio}";

            return email;
        }
        //Normaliza el email para comparaciones
        private static string TextoNormalizado(string text)
        {
            return text
                .Replace(" ", string.Empty)
                .ToLower();
        }




    }
}
