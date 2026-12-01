using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace JaratKezeloProjekt
{
    [TestFixture]
    public class JaratTeszt
    {
        JaratKezelo jk;

        [SetUp]
        private void Setup()
        {
            jk = new JaratKezelo();
        }


        [Test]
        public void SikeresHozzadas()
        {
            Assert.That(() => jk.UjJarat("AA-12", "alma", "körte", new DateTime(2026, 02, 12, 15, 00, 00)), Throws.Nothing);
        }


        [Test]
        public void NemEgyediAzonosit()
        {
            jk.UjJarat("AA-12", "alma", "körte", new DateTime(2026, 02, 12, 15, 00, 00));
            Assert.That(() => jk.UjJarat("AA-12", "alma", "körte", new DateTime(2026, 02, 12, 15, 00, 00)), Throws.TypeOf<InvalidOperationException>());
        }


        [Test]
        private void CelEsIndulasUgyanaz()
        {
            Assert.That(() => jk.UjJarat("AA-13", "alma", "alma", new DateTime(2026, 02, 12, 15, 00, 00)), Throws.TypeOf<ArgumentException>());
        }

        [Test]
        private void IndulasNegativ()
        {
            Assert.That(() => jk.UjJarat("AA-13", "alma", "alma", new DateTime(2025, 02, 12, 15, 00, 00)), Throws.TypeOf<ArgumentException>());
        }


    }
}
