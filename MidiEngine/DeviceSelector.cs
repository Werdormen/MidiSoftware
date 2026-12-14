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
            inputDevices[i].Dispose();
        }

        return deviceNames;
    }

    public InputDevice OpenDevice(string? deviceName)
    {
        if (string.IsNullOrWhiteSpace(deviceName))
        {
            throw new ArgumentException("Device name cannot be null or empty.", nameof(deviceName));
        }
        
        return InputDevice.GetByName(deviceName);
    }

    public bool CloseDevice(InputDevice? inputDevice)
    {
        if (inputDevice != null)
        {
            inputDevice.Dispose();
            return true;
        }

        return false;
    }
}