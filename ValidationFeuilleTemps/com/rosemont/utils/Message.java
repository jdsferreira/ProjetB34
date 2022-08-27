package com.rosemont.utils;

import java.util.ArrayList;

/**
 * Cette classe servira de contenu pour les messages de validation liés aux différentes règles
 * à vérifier sur les données extraites du fichier JSON d'entrée.
 * Elle utilise un tableau de type ArrayList<String> pour stocker ces messages de validation
 */
public class Message
{
    private ArrayList<String> messageList;

    public Message()
    {
        messageList = new ArrayList<String>();
    }

    public void addMessage(String message)
    {
        messageList.add(message);
    }

    //Pas sûr qu'on va en avoir besoin
    public ArrayList<String> getMessageList()
    {
        return messageList;
    }

    public void printMessages()
    {
        for(String aMessage : messageList)
        {
            System.out.println(aMessage);
        }
    }
}
