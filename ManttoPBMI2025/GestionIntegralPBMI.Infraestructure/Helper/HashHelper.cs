using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;

public static class HashHelper
{
    /// <summary>
    /// Genera un hash SHA256 en hexadecimal a partir de los valores de un diccionario.
    /// El orden de las claves es importante para la consistencia, por eso se ordenan alfabéticamente.
    /// </summary>
    /// <param name="fields">Diccionario con los campos del registro.</param>
    /// <returns>Hash SHA256 en formato hexadecimal.</returns>
    public static string GenerateSha256Hash(Dictionary<string, object> fields)
    {
        // Ordenar las claves para asegurar consistencia
        var sortedKeys = fields.Keys.OrderBy(k => k);
        var sb = new StringBuilder();

        foreach (var key in sortedKeys)
        {
            var value = fields[key]?.ToString() ?? string.Empty;
            sb.Append($"{key}:{value}|"); // Clave:valor|clave:valor...
        }

        string concatenated = sb.ToString();

        using (var sha = SHA256.Create())
        {
            var bytes = Encoding.UTF8.GetBytes(concatenated);
            var hash = sha.ComputeHash(bytes);
            return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
        }
    }

    /// <summary>
    /// Convierte cualquier objeto en un Dictionary<string, object> usando reflexión.
    /// Solo incluye propiedades públicas de instancia.
    /// </summary>
    /// <param name="obj">El objeto a convertir.</param>
    /// <returns>Diccionario con nombre de propiedad y valor.</returns>
    public static Dictionary<string, object> ToDictionaryFromObject(object obj)
    {
        if (obj == null) throw new ArgumentNullException(nameof(obj));
        var dict = new Dictionary<string, object>();
        var props = obj.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var prop in props)
        {
            var value = prop.GetValue(obj, null);
            dict[prop.Name] = value ?? string.Empty;
        }
        return dict;
    }
}