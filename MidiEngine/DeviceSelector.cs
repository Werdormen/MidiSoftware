using Melanchall.DryWetMidi.Multimedia;

namespace MidiEngine;

public class DeviceSelector
{
    public string[] ReturnDevices()
    {
        var inputDevices = InputDevice.GetAll().ToArray();
        var deviceNames = new string[inputDevices.Length];

        for (int i = 0; i < inputDevices.Length; i++)
        {
            deviceNames[i] = inputDevices[i].Name;
        }

        return deviceNames;
    }
    
    
}