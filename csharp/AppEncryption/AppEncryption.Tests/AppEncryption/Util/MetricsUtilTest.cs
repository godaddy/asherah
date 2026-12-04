using System;
using App.Metrics;
using GoDaddy.Asherah.AppEncryption.Util;
using Xunit;

namespace GoDaddy.Asherah.AppEncryption.Tests.AppEncryption.Util
{
    // MetricsUtil is process-wide, so these tests must not overlap tests that use metrics.
    [CollectionDefinition("Metrics state", DisableParallelization = true)]
    public class MetricsStateCollection
    {
    }

    [Collection("Metrics state")]
    public class MetricsUtilTest
    {
        [Fact]
        private void TestMetricsInstance()
        {
            WithRestoredMetrics(() =>
            {
                IMetrics metrics = AppMetrics.CreateDefaultBuilder().Build();
                MetricsUtil.SetMetricsInstance(metrics);

                Assert.Equal(metrics, MetricsUtil.MetricsInstance);
            });
        }

        [Fact]
        private void TestMetricsInstanceWithNull()
        {
            WithRestoredMetrics(() =>
            {
                MetricsUtil.SetMetricsInstance(null);

                Assert.Throws<ArgumentNullException>(() => MetricsUtil.MetricsInstance);
            });
        }

        [Fact]
        private void TestRestoresInitializedMetrics()
        {
            WithRestoredMetrics(() =>
            {
                IMetrics original = AppMetrics.CreateDefaultBuilder().Build();
                MetricsUtil.SetMetricsInstance(original);

                WithRestoredMetrics(() => MetricsUtil.SetMetricsInstance(null));

                Assert.Same(original, MetricsUtil.MetricsInstance);
            });
        }

        [Fact]
        private void TestRestoresUninitializedMetrics()
        {
            WithRestoredMetrics(() =>
            {
                MetricsUtil.SetMetricsInstance(null);

                WithRestoredMetrics(() => MetricsUtil.SetMetricsInstance(AppMetrics.CreateDefaultBuilder().Build()));

                Assert.Throws<ArgumentNullException>(() => MetricsUtil.MetricsInstance);
            });
        }

        [Fact]
        private void TestRestoresMetricsAfterException()
        {
            WithRestoredMetrics(() =>
            {
                IMetrics original = AppMetrics.CreateDefaultBuilder().Build();
                MetricsUtil.SetMetricsInstance(original);

                Assert.Throws<InvalidOperationException>(() => WithRestoredMetrics(() =>
                {
                    MetricsUtil.SetMetricsInstance(null);
                    throw new InvalidOperationException();
                }));

                Assert.Same(original, MetricsUtil.MetricsInstance);
            });
        }

        private static void WithRestoredMetrics(Action action)
        {
            IMetrics original;
            try
            {
                original = MetricsUtil.MetricsInstance;
            }
            catch (ArgumentNullException)
            {
                original = null;
            }

            try
            {
                action();
            }
            finally
            {
                MetricsUtil.SetMetricsInstance(original);
            }
        }
    }
}
