namespace NAutowired.Core.Models
{
    public class DependencyTreeModel
    {
        public DependencyTreeModel(DependencyModel dependency)
        {
            Dependency = dependency;
        }

        public DependencyTreeModel(DependencyTreeModel parentDependencyTree, DependencyModel dependency)
        {
            ParentDependencyTree = parentDependencyTree;
            Dependency = dependency;
        }

        public DependencyTreeModel ParentDependencyTree { get; set; }


        public DependencyModel Dependency { get; set; }

    }
}
