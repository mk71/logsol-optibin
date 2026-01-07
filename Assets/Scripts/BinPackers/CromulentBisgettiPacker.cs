using System.Collections.Generic;
using CromulentBisgetti.ContainerPacking;
using CromulentBisgetti.ContainerPacking.Algorithms;
using CromulentBisgetti.ContainerPacking.Entities;
using UnityEngine;

namespace BinPackers
{
    public class CromulentBisgettiPacker : IBinPackingService
    {
        public PackingResult Pack(Vector3 containerSize, Vector3 itemSize)
        {
            var quantity = 50;
            
            var result = Pack(containerSize, itemSize, quantity);
            while (result.UnpackedItemCount <= 0)
            {
                quantity += 20;
                result = Pack(containerSize, itemSize, quantity);
            }
            return result;
        }

        public PackingResult Pack(Vector3 containerSize, Vector3 itemSize, int quantity)
        {
            var packingResult = new PackingResult
            {
                UnpackedItemCount = 0,
                Items = new List<BinItem>(),
                Bounds = new Bounds(Vector3.zero, Vector3.zero)
            };

            List<Container> containers = new List<Container>();
            containers.Add(new Container(1, (decimal)containerSize.x, (decimal)containerSize.z, (decimal)containerSize.y));

            List<int> algorithms = new List<int>();
            algorithms.Add((int)AlgorithmType.EB_AFIT);

            List<Item> itemsToPack = new List<Item>();
            itemsToPack.Add(new Item(1, (decimal)itemSize.x, (decimal)itemSize.y, (decimal)itemSize.z, quantity));

            List<ContainerPackingResult> results = PackingService.Pack(containers, itemsToPack, algorithms);

            foreach (var result in results)
            {
                foreach (var algPackingResult in result.AlgorithmPackingResults)
                {
                    packingResult.UnpackedItemCount += algPackingResult.UnpackedItems.Count;

                    algPackingResult.PackedItems.ForEach(item =>
                    {
                        var packDim = new Vector3((float)item.PackDimX, (float)item.PackDimY, (float)item.PackDimZ);

                        var eulerRotation = Vector3.zero;
                        
                        if (Mathf.Approximately(packDim.x, itemSize.z))
                        {
                            eulerRotation = new Vector3(eulerRotation.x, 90, eulerRotation.z);
                        }
                        
                        if (Mathf.Approximately(packDim.y, itemSize.z))
                        {
                            eulerRotation = new Vector3(-90, eulerRotation.y, eulerRotation.z);
                        }
                        
                        if (Mathf.Approximately(packDim.x, itemSize.y))
                        {
                            eulerRotation = new Vector3(eulerRotation.x, eulerRotation.y, 90);
                        }
                        
                        var binItem = new BinItem()
                        {
                            Id = item.ID.ToString(),
                            Dimensions = itemSize,
                            Position = new Vector3((float)item.CoordX, (float)item.CoordY, (float)item.CoordZ),
                            Rotation = eulerRotation
                        };
                        packingResult.Items.Add(binItem);
                        var bounds = new Bounds(binItem.Position, packDim);
                        
                        packingResult.Bounds.Encapsulate(bounds);
                       

                        Debug.Log($"Packed item: {item.ID}");
                    });
                }
            }
            return packingResult;
        }
    }
}