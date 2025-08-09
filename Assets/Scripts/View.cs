using UnityEngine;
using UnityEngine.UI;

public class View : MonoBehaviour
{
    public ViewSo viewSo;
    public GameObject headerContainer;
    public GameObject bodyContainer;
    public GameObject footerContainer;

    private Image imageHeader;
    private Image imageBody;
    private Image imageFooter;

    private VerticalLayoutGroup verticalLayoutGroup;


    private void Awake()
    {
        Init();
    }

    private void Init()
    {
        Setup();
        Configure();
    }

    private void Setup()
    {
        verticalLayoutGroup = GetComponent<VerticalLayoutGroup>();
        imageHeader = headerContainer.GetComponent<Image>();
        imageBody = bodyContainer.GetComponent<Image>();
        imageFooter = footerContainer.GetComponent<Image>();
    }

    private void Configure()
    {
        verticalLayoutGroup.padding = viewSo.padding;
        verticalLayoutGroup.spacing = viewSo.spacing;

        imageHeader.color = viewSo.themeSo.bgPrimary;
        imageBody.color = viewSo.themeSo.bgPrimary;
        imageFooter.color = viewSo.themeSo.bgPrimary;
    }
    
    private void OnValidate() {
        Init();
    }
}
