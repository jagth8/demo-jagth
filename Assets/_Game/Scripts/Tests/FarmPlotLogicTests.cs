using NUnit.Framework;

namespace Gra.Tests
{
    public class FarmPlotLogicTests
    {
        [Test]
        public void StartsEmptyAndPlantingStartsGrowing()
        {
            var plot = new FarmPlotLogic(30f);
            Assert.AreEqual(PlotState.Empty, plot.State);
            Assert.IsTrue(plot.Plant(100.0));
            Assert.AreEqual(PlotState.Growing, plot.State);
        }

        [Test]
        public void CannotPlantOnOccupiedPlot()
        {
            var plot = new FarmPlotLogic(30f);
            plot.Plant(0.0);
            Assert.IsFalse(plot.Plant(1.0));
        }

        [Test]
        public void BecomesReadyAfterGrowTimeOnlyOnce()
        {
            var plot = new FarmPlotLogic(30f);
            plot.Plant(10.0);
            Assert.IsFalse(plot.Update(39.9));
            Assert.AreEqual(PlotState.Growing, plot.State);
            Assert.IsTrue(plot.Update(40.0));
            Assert.AreEqual(PlotState.Ready, plot.State);
            Assert.IsFalse(plot.Update(50.0));
        }

        [Test]
        public void ProgressAndSecondsLeftAreClamped()
        {
            var plot = new FarmPlotLogic(20f);
            Assert.AreEqual(0f, plot.Progress(5.0));
            plot.Plant(0.0);
            Assert.AreEqual(0.5f, plot.Progress(10.0), 0.001f);
            Assert.AreEqual(10f, plot.SecondsLeft(10.0), 0.001f);
            Assert.AreEqual(0f, plot.Progress(-5.0));
            Assert.AreEqual(1f, plot.Progress(500.0));
            Assert.AreEqual(0f, plot.SecondsLeft(500.0));
        }

        [Test]
        public void ClearReturnsToEmptyAndAllowsReplanting()
        {
            var plot = new FarmPlotLogic(5f);
            plot.Plant(0.0);
            plot.Update(5.0);
            plot.Clear();
            Assert.AreEqual(PlotState.Empty, plot.State);
            Assert.IsTrue(plot.Plant(6.0));
        }

        [Test]
        public void ZeroGrowTimeIsReadyImmediately()
        {
            var plot = new FarmPlotLogic(0f);
            plot.Plant(1.0);
            Assert.AreEqual(PlotState.Ready, plot.State);
            Assert.AreEqual(1f, plot.Progress(1.0));
        }
    }
}
