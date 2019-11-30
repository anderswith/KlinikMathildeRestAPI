using Microsoft.VisualStudio.TestTools.UnitTesting;
using KlinikMathilde.Core.Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using KlinikMathilde.Core.ApplicationServices.Exceptions;

namespace KlinikMathilde.Core.Helpers.Tests
{
    [TestClass()]
    public class PasswordValidatorTests
    {
        [TestMethod()]
        public void TooShortPasswordTest()
        {
            IPasswordValidator validator = new PasswordValidator();
            Assert.ThrowsException<InvalidPasswordException>(() => validator.ValidatePassword("short1"));
        }
        [TestMethod()]
        public void NoNumberPasswordTest()
        {
            IPasswordValidator validator = new PasswordValidator();
            Assert.ThrowsException<InvalidPasswordException>(() => validator.ValidatePassword("longpassnonumbeR"));
        }
        [TestMethod()]
        public void NoCapitalLettersPasswordTest()
        {
            IPasswordValidator validator = new PasswordValidator();
            Assert.ThrowsException<InvalidPasswordException>(() => validator.ValidatePassword("rightpass1212"));
        }
        [TestMethod()]
        public void NoSmallLettersPasswordTest()
        {
            IPasswordValidator validator = new PasswordValidator();
            Assert.ThrowsException<InvalidPasswordException>(() => validator.ValidatePassword("PASSISONLYBIG1221"));
        }
        [TestMethod()]
        public void MustNotContainTheWordPasswordTest()
        {
            IPasswordValidator validator = new PasswordValidator();
            Assert.ThrowsException<InvalidPasswordException>(() => validator.ValidatePassword("passwordELSECORRECT231"));
        }
    }
}