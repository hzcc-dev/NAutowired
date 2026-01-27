using NAutowired.Core.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace NAutowired.Core.Extensions
{
    internal static class TypeExtension
    {
        private readonly static Type baseType = typeof(object);
        private readonly static Type autowiredAttributeType = typeof(AutowiredAttribute);

        internal static List<MemberInfo> GetFullMembers(this Type type)
        {
            BindingFlags bindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            List<MemberInfo> memberInfos = new List<MemberInfo>();
            while (type != baseType)
            {
                memberInfos.AddRange(type.GetMembers(bindingFlags).Where(memberInfo => (memberInfo.MemberType == MemberTypes.Field || memberInfo.MemberType == MemberTypes.Property) && memberInfo.GetCustomAttribute(autowiredAttributeType, false) != null));
                type = type.BaseType;
            }
            return memberInfos;
        }
    }
}
