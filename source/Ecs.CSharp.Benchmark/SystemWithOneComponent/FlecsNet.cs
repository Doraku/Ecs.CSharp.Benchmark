using BenchmarkDotNet.Attributes;
using Ecs.CSharp.Benchmark.Contexts;
using Ecs.CSharp.Benchmark.Contexts.Arch_Components;
using Flecs.NET.Core;

namespace Ecs.CSharp.Benchmark
{
    public partial class SystemWithOneComponent
    {
        [Context]
        private readonly FlecsContext _flecs;

        private sealed class FlecsContext : FlecsNetBaseContext
        {
            public Query query;

            public FlecsContext(int entityCount, int entityPadding)
            {
                for (int i = 0; i < entityCount; ++i)
                {
                    for (int j = 0; j < entityPadding; ++j)
                    {
                        World.Entity();
                    }

                    World.Entity().Add<Component1>();

                }
                query = World.QueryBuilder().With<Component1>().Build();
            }
        }

        [BenchmarkCategory(Categories.FlecsNet)]
        [Benchmark]
        public void FlecsNet_Each()
        {
            using Query<Component1> query = _flecs.World.Query<Component1>();

            query.Each((ref Component1 c1) =>
            {
                c1.Value += 1;
            });
        }

        [BenchmarkCategory(Categories.FlecsNet)]
        [Benchmark]
        public void FlecsNet_Iter()
        {
            using Query<Component1> query = _flecs.World.Query<Component1>();

            query.Iter((Iter it, Field<Component1> c1) =>
            {
                foreach (int i in it)
                {
                    c1[i].Value += 1;
                }
            });
        }
    }
}
