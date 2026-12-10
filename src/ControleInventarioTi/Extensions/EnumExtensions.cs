using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace ControleInventarioTi.Extensions;

/// <summary>Exibe o nome amigável de um enum (atributo [Display]) nas telas.</summary>
public static class EnumExtensions
{
    /// <summary>Retorna o <see cref="DisplayAttribute.Name"/> do valor, ou o nome do membro quando não houver.</summary>
    public static string NomeAmigavel(this Enum valor)
    {
        var campo = valor.GetType().GetField(valor.ToString());
        var nome = campo?.GetCustomAttribute<DisplayAttribute>()?.Name;
        return nome ?? valor.ToString();
    }
}
