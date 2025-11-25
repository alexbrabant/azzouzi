using Logic;
using System;
using Xunit;

namespace TestLogic
{
    // Classe concrète permettant de tester une classe abstraite
    public class FakeEducationalElement : EducationalElement
    {
    }

    public class TestEducationalElt
    {
        [Fact]
        public void TestName()
        {
            EducationalElement element = new FakeEducationalElement();

            Assert.Throws<Exception>(() => element.Name = "");

            element.Name = "toto";
            Assert.Equal("toto", element.Name);
        }

        [Fact]
        public void TestCoef()
        {
            EducationalElement elt = new FakeEducationalElement();

            Assert.Throws<Exception>(() => elt.Coef = -1);

            elt.Coef = 1.5f;
            Assert.Equal(1.5f, elt.Coef, 3f);
        }

        [Fact]
        public void TestEqual()
        {
            EducationalElement e1 = new FakeEducationalElement() { Coef = 2.5f, Name = "Test" };
            EducationalElement e2 = new FakeEducationalElement() { Coef = 2.5f, Name = "Test" };
            EducationalElement e3 = new FakeEducationalElement() { Coef = 2f, Name = "Test" };
            EducationalElement e4 = new FakeEducationalElement() { Coef = 2.5f, Name = "TEST" };

            Assert.Equal(e1, e2);
            Assert.NotEqual(e1, e3);
            Assert.NotEqual(e1, e4);
        }
    }
}
