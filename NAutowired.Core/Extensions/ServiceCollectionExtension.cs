using Microsoft.Extensions.DependencyInjection;
using NAutowired.Core.Attributes;
using NAutowired.Core.Exceptions;
using NAutowired.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace NAutowired.Core.Extensions
{
    public static class ServiceCollectionExtension
    {
        private static List<DependencyModel> container;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="services"></param>
        /// <param name="assemblies">assembly name</param>
        public static void AutoRegisterDependency(this IServiceCollection services, IEnumerable<string> assemblies)
        {
            if (assemblies == null || !assemblies.Any())
            {
                return;
            }

            container = new List<DependencyModel>();
            IEnumerable<Type> types = assemblies.SelectMany(t => Assembly.Load(t).GetTypes());
            foreach (var type in types)
            {
                foreach (var attribute in type.GetCustomAttributes(typeof(IServiceAttribute), false))
                {
                    IServiceAttribute attr = attribute as IServiceAttribute;
                    container.Add(new DependencyModel
                    {
                        Lifetime = attr.DependencyInjectionMode,
                        Type = type,
                        ImplementInterface = attr.ImplementInterface
                    });
                }
            }

            AddDependencyInjection(services);
        }

        private static void AddDependencyInjection(IServiceCollection services)
        {
            foreach (var service in container)
            {
                CheckDependencyTree(new DependencyTreeModel(service));

                Func<Type, Type, IServiceCollection> addService = null;
                switch (service.Lifetime)
                {
                    case Lifetime.Transient:
                        addService = services.AddTransient;
                        break;
                    case Lifetime.Scoped:
                        addService = services.AddScoped;
                        break;
                    case Lifetime.Singleton:
                        addService = services.AddSingleton;
                        break;
                }

                addService(service.Type, service.Type);
                if (service.ImplementInterface == null)
                {
                    foreach (var @interface in service.Type.GetInterfaces())
                    {
                        addService(@interface, service.Type);
                    }
                }
                else
                {
                    addService(service.ImplementInterface, service.Type);
                }
            }

        }

        /// <summary>
        /// 分析检查依赖树
        /// </summary>
        /// <param name="item"></param>
        private static void CheckDependencyTree(DependencyTreeModel item)
        {
            Stack<DependencyTreeModel> items = new Stack<DependencyTreeModel>();
            items.Push(item);
            while (items.Count > 0)
            {
                DependencyTreeModel current = items.Pop();
                List<MemberInfo> members = current.Dependency.Type.GetFullMembers();
                foreach (var memberInfo in members)
                {
                    var depType = memberInfo.GetCustomAttribute<AutowiredAttribute>(false).RealType ?? memberInfo.GetRealType();

                    //自己依赖自己
                    if (depType == current.Dependency.Type)
                    {
                        throw new UnableResolveDependencyException($"Unable to resolve dependency {depType.FullName}.");
                    }

                    //从依赖链路确认是否有循环依赖
                    var ancestor = GetFromDependencyTree(current.ParentDependencyTree, depType);
                    if (ancestor != null)
                    {
                        //如果是Transient模式则无法支持
                        if (ancestor.Dependency.Lifetime == Lifetime.Transient)
                        {
                            throw new UnableResolveDependencyException($"Unable to resolve dependency {depType.FullName}. {ancestor.Dependency.Type.FullName} DependencyInjectionMode should not be Transient when using circular dependencies");
                        }
                        continue;
                    }

                    //查看是否声明自动注册
                    var service = container.FirstOrDefault(t => t.Type == depType);
                    if (service != null)
                    {
                        items.Push(new DependencyTreeModel(current, service));
                    }
                }
            }
        }

        /// <summary>
        /// 递归查找父节点
        /// </summary>
        /// <param name="item"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        private static DependencyTreeModel GetFromDependencyTree(DependencyTreeModel item, Type type)
        {
            while (item != null)
            {
                if (item.Dependency.Type == type)
                {
                    return item;
                }
                item = item.ParentDependencyTree;
            }
            return null;
        }

    }
}
