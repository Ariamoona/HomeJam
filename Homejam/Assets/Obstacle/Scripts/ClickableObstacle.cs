using UnityEngine;
using UnityEngine.UI;

public class ClickableObstacle : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveStep = 1f;
    public float leftBound = -10f;
    public float rightBound = 10f;

    [Header("UI References")]
    public Button leftButton;
    public Button rightButton;
    public Button resetButton;
    public Button closeButton;
    public Text positionText;
    public GameObject uiPanel;

    [Header("Visual")]
    public Color selectedColor = Color.yellow;
    public Color normalColor = Color.white;
    public Color hoverColor = new Color(1f, 0.92f, 0.5f, 1f);

    private SpriteRenderer spriteRenderer;
    private Collider2D objectCollider;
    private Vector3 startPosition;
    private bool isSelected = false;
    private bool isMouseOver = false;

    void Awake()
    {
        CheckComponents();
    }

    void Start()
    {
        startPosition = transform.position;
        SetupUI();

        if (uiPanel != null)
            uiPanel.SetActive(false);
    }

    void CheckComponents()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        }

        objectCollider = GetComponent<Collider2D>();
        if (objectCollider == null)
        {
            objectCollider = gameObject.AddComponent<BoxCollider2D>();
        }

        objectCollider.enabled = true;
        objectCollider.isTrigger = false;

        if (gameObject.layer != 0)
        {
            gameObject.layer = 0;
        }
    }

    void SetupUI()
    {
        if (leftButton != null)
            leftButton.onClick.AddListener(MoveLeft);

        if (rightButton != null)
            rightButton.onClick.AddListener(MoveRight);

        if (resetButton != null)
            resetButton.onClick.AddListener(ResetPosition);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        UpdatePositionText();
    }

    void Update()
    {
        CheckMouseOver();

        if (isSelected && Input.GetKeyDown(KeyCode.Escape))
        {
            ClosePanel();
        }
    }

    void CheckMouseOver()
    {
        if (Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, Mathf.Infinity);

        bool wasMouseOver = isMouseOver;
        isMouseOver = hit.collider != null && hit.collider.gameObject == gameObject;

        if (wasMouseOver != isMouseOver)
        {
            UpdateColor();
        }
    }

    void OnMouseEnter()
    {
        isMouseOver = true;
        UpdateColor();
    }

    void OnMouseOver()
    {
        if (!isMouseOver)
        {
            isMouseOver = true;
            UpdateColor();
        }
    }

    void OnMouseExit()
    {
        isMouseOver = false;
        UpdateColor();
    }

    void OnMouseDown()
    {
        Debug.Log($"Клик по {gameObject.name}, isSelected: {isSelected}");

        if (!isSelected)
        {
            SelectObstacle();
        }
        else
        {
            if (uiPanel != null)
            {
                if (!uiPanel.activeSelf)
                {
                    ShowPanel();
                }
                else
                {
                }
            }
        }
    }

    void SelectObstacle()
    {
        ClickableObstacle[] allObstacles = FindObjectsOfType<ClickableObstacle>();
        foreach (var obstacle in allObstacles)
        {
            if (obstacle != this && obstacle.isSelected)
            {
                obstacle.DeselectObstacle();
            }
        }

        isSelected = true;
        ShowPanel();
        UpdateColor();
        UpdatePositionText();

        Debug.Log($"ОБЪЕКТ {gameObject.name} ВЫБРАН");
    }

    void DeselectObstacle()
    {
        isSelected = false;

        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
        }

        UpdateColor();

        Debug.Log($"ОБЪЕКТ {gameObject.name} НЕ ВЫБРАН");
    }

    void ShowPanel()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(true);
            Debug.Log($"Панель показана для {gameObject.name}");
        }
    }

    public void ClosePanel()
    {
        if (uiPanel != null)
        {
            uiPanel.SetActive(false);
            Debug.Log($"Панель закрыта для {gameObject.name}");

        }
    }

    public void Deselect()
    {
        DeselectObstacle();
    }

    public void TogglePanel()
    {
        if (uiPanel != null)
        {
            bool isActive = uiPanel.activeSelf;
            uiPanel.SetActive(!isActive);
            Debug.Log($"Панель {(isActive ? "скрыта" : "показана")} для {gameObject.name}");
        }
    }

    void UpdateColor()
    {
        if (spriteRenderer == null) return;

        if (isSelected)
        {
            spriteRenderer.color = selectedColor;
        }
        else if (isMouseOver)
        {
            spriteRenderer.color = hoverColor;
        }
        else
        {
            spriteRenderer.color = normalColor;
        }
    }

    public void MoveLeft()
    {
        if (!isSelected) return;

        Vector3 newPos = transform.position + Vector3.left * moveStep;
        newPos.x = Mathf.Clamp(newPos.x, leftBound, rightBound);
        transform.position = newPos;
        UpdatePositionText();
    }

    public void MoveRight()
    {
        if (!isSelected) return;

        Vector3 newPos = transform.position + Vector3.right * moveStep;
        newPos.x = Mathf.Clamp(newPos.x, leftBound, rightBound);
        transform.position = newPos;
        UpdatePositionText();
    }

    public void ResetPosition()
    {
        if (!isSelected) return;

        transform.position = startPosition;
        UpdatePositionText();
    }

    void UpdatePositionText()
    {
        if (positionText != null)
        {
            positionText.text = $"X: {transform.position.x:F1}";
        }
    }

    public void SetAsStartPosition()
    {
        startPosition = transform.position;
        Debug.Log($"{gameObject.name}: новая стартовая позиция {startPosition}");
    }

    public bool IsSelected()
    {
        return isSelected;
    }

    void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            Gizmos.color = Color.green;
            Vector3 left = new Vector3(leftBound, transform.position.y, 0);
            Vector3 right = new Vector3(rightBound, transform.position.y, 0);
            Gizmos.DrawLine(left, right);
        }
    }
}