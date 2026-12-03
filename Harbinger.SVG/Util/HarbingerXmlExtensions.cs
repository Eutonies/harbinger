using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Harbinger.SVG.Util;

internal static class HarbingerXmlExtensions
{

    extension(XmlNodeList nodeList) 
    {
        public List<TOut> AsList<TOut>() where TOut : class
        {
            var enumer = new EnumerableImpl<TOut>(nodeList.GetEnumerator());
            var list = new List<TOut>(enumer);
            return list;
        }


    }

    private class EnumerableImpl<T> : IEnumerable<T> where T : class
    {

        private IEnumerator _nodeListEnumerator;

        public EnumerableImpl(IEnumerator nodeListEnumerator)
        {
            _nodeListEnumerator = nodeListEnumerator;
        }

        public IEnumerator<T> GetEnumerator() => Enumerate();

        public IEnumerator<T> Enumerate()
        {
            while (_nodeListEnumerator.MoveNext())
            {
                var next = _nodeListEnumerator.Current as T;
                if (next != null)
                    yield return next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            var enumer = Enumerate();
            while (enumer.MoveNext())
                yield return enumer.Current;
        }
    }
}
