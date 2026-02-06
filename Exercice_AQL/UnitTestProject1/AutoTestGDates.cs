using GestionDesDates;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;


namespace UnitTestProject1
{
    [TestClass]
    public class AutoTestGDates
    {
        [TestMethod]
        public void PremierJourDeLAnnee_Retourne1()
        {
            //Arrange
            int day = 1;
            int month = 1;
            int year = 2026;

            //Act
            int result = GDates.GetDayNumberInYear(day, month, year);

            //Assert
            Assert.AreEqual(1, result);
        }

        [TestMethod]
        public void DernierJourDeLAnnee_Retourne365()
        {
            //Arrange
            int day = 31;
            int month = 12;
            int year = 2026;  // année NON bissextile

            //Act
            int result = GDates.GetDayNumberInYear(day, month, year);

            //Assert
            Assert.AreEqual(365, result);
        }

        [TestMethod]
        public void AnneeBissextile_DernierJourDeLAnnee_Retourne366()
        {
            //Arrange
            int day = 31;
            int month = 12;
            int year = 2024; // année bissextile

            //Act
            int result = GDates.GetDayNumberInYear(day, month, year);

            //Assert
            Assert.AreEqual(366, result);
        }

        [TestMethod]
        public void MoisQuiNExistePas_RetourneException()
        {
            //Arrange
            int day = 10;
            int month = 13; // invalide
            int year = 2026;

            //Act + Assert
            Assert.ThrowsException<ArgumentException>(() =>
                GDates.GetDayNumberInYear(day, month, year));
        }

        [TestMethod]
        public void JourQuiNExistePas_RetourneException()
        {
            //Arrange
            int day = 32;       // invalide
            int month = 1;
            int year = 2026;

            //Act + Assert
            Assert.ThrowsException<ArgumentException>(() =>
                GDates.GetDayNumberInYear(day, month, year));
        }

        [TestMethod]
        public void VingtNeufFevrierQuiNExistePas_RetourneException()
        {
            //Arrange
            int day = 29;
            int month = 2;
            int year = 2025;  // non bissextile

            //Act + Assert
            Assert.ThrowsException<ArgumentException>(() =>
                GDates.GetDayNumberInYear(day, month, year));
        }
    }

    //          TESTS : isLeapYear
    [TestClass]
    public sealed class Tests_fct_isLeapYear
    {
        [TestMethod]
        public void AnneeBissextile_ReturnTrue()
        {
            //Arrange
            int year = 2024;

            //Act
            bool result = GDates.isLeapYear(year);

            //Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void NotAnneeBissextile_ReturnFalse()
        {
            //Arrange
            int year = 2025;

            //Act
            bool result = GDates.isLeapYear(year);

            //Assert
            Assert.IsFalse(result);
        }
    }
}
    

