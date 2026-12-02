
using System.Collections.Generic;
using MensageiroIF.Dominio;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MensageiroIF.Teste
{
    [TestClass]
    public class UsuarioTestes
    {
        [TestMethod]
        public void Equals_MesmoApelido_DevolveTrue()
        {
            // Preparar
            Usuario usuario1 = new Usuario("ana");
            Usuario usuario2 = new Usuario("ana");

            // Agir
            bool resultado = usuario1.Equals(usuario2);

            // Conferir
            Assert.IsTrue(resultado);
        }

        [TestMethod]
        public void Equals_ApelidosDiferentes_DevolveFalse()
        {
            // Preparar
            Usuario usuario1 = new Usuario("ana");
            Usuario usuario2 = new Usuario("bruno");

            // Agir
            bool resultado = usuario1.Equals(usuario2);

            // Conferir
            Assert.IsFalse(resultado);
        }

        [TestMethod]
        public void HashSet_ApelidosIguais_NaoAdicionaDuplicatas()
        {
            // Preparar
            HashSet<Usuario> usuarios =
                new HashSet<Usuario>();

            Usuario usuario1 = new Usuario("ana");
            Usuario usuario2 = new Usuario("ana");

            // Agir
            usuarios.Add(usuario1);
            usuarios.Add(usuario2);

            // Conferir
            Assert.AreEqual(1, usuarios.Count);

            Assert.AreEqual(
                usuario1.GetHashCode(),
                usuario2.GetHashCode());
        }
    }
}
