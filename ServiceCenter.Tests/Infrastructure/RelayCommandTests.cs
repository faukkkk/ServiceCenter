using System;
using ServiceCenter.Infrastructure;
using Xunit;

namespace ServiceCenter.Tests.Infrastructure
{
    public class RelayCommandTests
    {
        [Fact]
        public void Execute_ShouldCallAction()
        {
            var called = false;
            var command = new RelayCommand(() => called = true);

            command.Execute(null);

            Assert.True(called);
        }

        [Fact]
        public void CanExecute_ShouldReturnTrue_WhenPredicateNull()
        {
            var command = new RelayCommand(() => { });

            Assert.True(command.CanExecute(null));
        }

        [Fact]
        public void CanExecute_ShouldReturnPredicateResult()
        {
            var canExecute = false;
            var command = new RelayCommand(() => { }, () => canExecute);

            Assert.False(command.CanExecute(null));
            canExecute = true;
            Assert.True(command.CanExecute(null));
        }
    }
}
