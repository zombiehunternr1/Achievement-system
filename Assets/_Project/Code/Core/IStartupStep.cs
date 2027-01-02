using System.Collections;

public interface IStartupStep
{
    IEnumerator Initialize();
}