namespace RoiRit.Legacy
{
using UnityEngine;

public class PuppetSlot : MonoBehaviour
{
    [Header("Hiệu ứng sóng nước hoặc bục")]
    public GameObject waterRippleEffect;

    [Header("Trạng thái Slot")]
    public bool isUnlocked = false;
    public PuppetData currentPuppet;
    public GameObject spawnedPuppetObj;

    [Header("Cài đặt hiển thị con rối")]
    public string puppetSortingLayerName = "Default";
    public int puppetSortingOrder = 10;
    public Vector2 defaultPuppetSize = new Vector2(1.5f, 1.5f); // Kích thước tự tạo nếu không có Prefab

    public void UpdateRippleVisual()
    {
        if (waterRippleEffect != null)
        {
            waterRippleEffect.SetActive(isUnlocked && currentPuppet == null);
        }
    }

    public void SetUnlocked(bool unlocked)
    {
        isUnlocked = unlocked;
        gameObject.SetActive(true);
        UpdateRippleVisual();
    }

    public bool IsAvailable()
    {
        return isUnlocked && currentPuppet == null;
    }

    public void PlacePuppet(PuppetData data)
    {
        currentPuppet = data;

        if (data == null)
        {
            Debug.LogError("[PuppetSlot] PuppetData bị null!");
            return;
        }

        // TRƯỜNG HỢP 1: CÓ SẴN PREFAB
        if (data.puppetPrefab != null)
        {
            spawnedPuppetObj = Instantiate(data.puppetPrefab, transform.position, Quaternion.identity, transform);
            spawnedPuppetObj.transform.localPosition = new Vector3(0, 0, -0.5f);
            spawnedPuppetObj.transform.localRotation = Quaternion.identity;
            spawnedPuppetObj.transform.localScale = Vector3.one;

            ApplyMaterialToRenderers(spawnedPuppetObj, data.puppetCropMaterial);
        }
        // TRƯỜNG HỢP 2: KHÔNG CÓ PREFAB -> TỰ TẠO VẬT THỂ MANG MATERIAL
        else if (data.puppetCropMaterial != null)
        {
            Debug.LogWarning($"[PuppetSlot] '{data.puppetName}' chưa có Prefab, hệ thống tự tạo khung hiển thị cho Material!");
            
            spawnedPuppetObj = GameObject.CreatePrimitive(PrimitiveType.Quad);
            spawnedPuppetObj.name = $"Puppet_{data.puppetName}";
            spawnedPuppetObj.transform.SetParent(transform);
            spawnedPuppetObj.transform.localPosition = new Vector3(0, 0, -0.5f);
            spawnedPuppetObj.transform.localRotation = Quaternion.identity;
            spawnedPuppetObj.transform.localScale = new Vector3(defaultPuppetSize.x, defaultPuppetSize.y, 1f);

            // Xóa Collider của Quad để tránh va chạm vật lý
            Collider col = spawnedPuppetObj.GetComponent<Collider>();
            if (col != null) Destroy(col);

            MeshRenderer mr = spawnedPuppetObj.GetComponent<MeshRenderer>();
            if (mr != null)
            {
                mr.material = data.puppetCropMaterial;
                mr.sortingOrder = puppetSortingOrder;
                if (!string.IsNullOrEmpty(puppetSortingLayerName))
                {
                    mr.sortingLayerName = puppetSortingLayerName;
                }
            }
        }
        else
        {
            Debug.LogError($"[PuppetSlot] '{data.puppetName}' thiếu cả Prefab lẫn Material!");
        }

        Debug.Log($"<color=green>[PuppetSlot] Đã hiển thị hình ảnh {data.puppetName} lên bục!</color>");
        UpdateRippleVisual();
    }

    private void ApplyMaterialToRenderers(GameObject target, Material mat)
    {
        if (mat == null) return;

        SpriteRenderer[] srs = target.GetComponentsInChildren<SpriteRenderer>(true);
        foreach (var sr in srs)
        {
            sr.material = mat;
            sr.sortingOrder = puppetSortingOrder;
            if (!string.IsNullOrEmpty(puppetSortingLayerName))
            {
                sr.sortingLayerName = puppetSortingLayerName;
            }
        }

        MeshRenderer[] mrs = target.GetComponentsInChildren<MeshRenderer>(true);
        foreach (var mr in mrs)
        {
            mr.material = mat;
            mr.sortingOrder = puppetSortingOrder;
            if (!string.IsNullOrEmpty(puppetSortingLayerName))
            {
                mr.sortingLayerName = puppetSortingLayerName;
            }
        }
    }

    public void RemovePuppet()
    {
        if (spawnedPuppetObj != null)
        {
            Destroy(spawnedPuppetObj);
            spawnedPuppetObj = null;
        }

        currentPuppet = null;
        UpdateRippleVisual();
    }
}
}
