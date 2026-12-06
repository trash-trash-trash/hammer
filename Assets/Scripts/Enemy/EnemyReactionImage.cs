using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum Reaction
{
    None,
    AggroExclamation,
    Exclamation,
    Confused,
    HappyFace
}

public class EnemyReactionImage : MonoBehaviour
{
    public NailAntAIBrain brain;

    public Image reactionImage;

    public Sprite aggroExclamationSprite;
    public Sprite confusionSprite;
    public Sprite exclamationSprite;
    public Sprite happyFaceSprite;

    private Dictionary<Reaction, Sprite> reactionSpritesDict = new Dictionary<Reaction, Sprite>();

    void Awake()
    {
        reactionSpritesDict.Add(Reaction.AggroExclamation, aggroExclamationSprite);
        reactionSpritesDict.Add(Reaction.Confused, confusionSprite);
        reactionSpritesDict.Add(Reaction.Exclamation, exclamationSprite);
        reactionSpritesDict.Add(Reaction.HappyFace, happyFaceSprite);
        reactionSpritesDict.Add(Reaction.None, null);

        reactionImage.sprite = null;
        reactionImage.color = new Color(reactionImage.color.r, reactionImage.color.g, reactionImage.color.b, 0f);
        
        brain.AnnounceReactionImage += SetReactionImage;
    }

    private void SetReactionImage(Reaction newReaction)
    {
        if (reactionSpritesDict.TryGetValue(newReaction, out Sprite reactionSprite))
        {
            reactionImage.sprite = reactionSprite;

            if (newReaction == Reaction.None)
            {
                reactionImage.color = new Color(reactionImage.color.r, reactionImage.color.g, reactionImage.color.b, 0f);
            }
            else
            {
                reactionImage.color = new Color(reactionImage.color.r, reactionImage.color.g, reactionImage.color.b, 1f);
            }
        }
    }

    private void OnDestroy()
    {
        brain.AnnounceReactionImage -= SetReactionImage;
    }
}