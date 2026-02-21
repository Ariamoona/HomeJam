using UnityEngine;

public class ClickDiagnostic : MonoBehaviour
{
    void Start()
    {
        Debug.Log($"=== ДИАГНОСТИКА {gameObject.name} ===");

        CheckComponent<SpriteRenderer>("SpriteRenderer");
        CheckComponent<Collider2D>("Collider2D");

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            Debug.Log($"Collider2D тип: {col.GetType()}");
            Debug.Log($"Collider2D enabled: {col.enabled}");
            Debug.Log($"Collider2D isTrigger: {col.isTrigger}");
            Debug.Log($"Collider2D bounds: {col.bounds}");
        }

        Debug.Log($"Layer: {LayerMask.LayerToName(gameObject.layer)} (индекс: {gameObject.layer})");

        Debug.Log($"Tag: {gameObject.tag}");

        Debug.Log($"Main Camera: {(Camera.main != null ? Camera.main.name : "НЕ НАЙДЕНА")}");

        Debug.Log($"Physics2D.queriesHitTriggers: {Physics2D.queriesHitTriggers}");
        Debug.Log($"Physics2D.queriesStartInColliders: {Physics2D.queriesStartInColliders}");

        Debug.Log("=====================================");
    }

    void CheckComponent<T>(string name) where T : Component
    {
        T comp = GetComponent<T>();
        Debug.Log($"{name}: {(comp != null ? "ЕСТЬ" : "НЕТ")}");
    }

    void OnMouseEnter()
    {
        Debug.Log($"✅ OnMouseEnter: {gameObject.name}");
    }

    void OnMouseOver()
    {
        Debug.Log($"✅ OnMouseOver: {gameObject.name}");
    }

    void OnMouseExit()
    {
        Debug.Log($"✅ OnMouseExit: {gameObject.name}");
    }

    void OnMouseDown()
    {
        Debug.Log($"✅ OnMouseDown: {gameObject.name} - КЛИК!");
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity);

            if (hit.collider != null)
            {
                Debug.Log($"🔍 Raycast попал в: {hit.collider.gameObject.name}");
            }
            else
            {
            }
        }
    }
}