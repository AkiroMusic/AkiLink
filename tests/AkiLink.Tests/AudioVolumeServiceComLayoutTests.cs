using System.Reflection;
using System.Runtime.InteropServices;

namespace AkiLink.Tests;

/// <summary>
/// Guards the CoreAudio [ComImport] interface layouts against the Windows SDK
/// headers (mmdeviceapi.h / endpointvolume.h). Declaration order is the native
/// vtable order once the three IUnknown slots are skipped, so any shuffle or
/// missing method dispatches to the wrong native function.
/// </summary>
public class AudioVolumeServiceComLayoutTests
{
    private static readonly Type AudioVolumeServiceType =
        typeof(AkiLink.Services.AudioVolumeService);

    private static Type NestedInterface(string name)
    {
        var type = AudioVolumeServiceType.GetNestedType(name, BindingFlags.NonPublic);
        Assert.NotNull(type);
        Assert.True(type!.IsInterface, $"{name} must be an interface");
        return type;
    }

    [Fact]
    public void IMMDeviceEnumerator_HasExpectedGuid()
    {
        var type = NestedInterface("IMMDeviceEnumerator");
        var guid = type.GetCustomAttribute<GuidAttribute>();
        Assert.NotNull(guid);
        Assert.Equal("A95664D2-9614-4F35-A746-DE8DB63617E6", guid!.Value.ToUpperInvariant());
    }

    [Fact]
    public void IMMDeviceEnumerator_DeclaresMethodsInNativeVtableOrder()
    {
        var type = NestedInterface("IMMDeviceEnumerator");
        var names = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name)
            .ToArray();
        Assert.Equal(
            new[]
            {
                "EnumAudioEndpoints",
                "GetDefaultAudioEndpoint",
                "GetDevice",
                "RegisterEndpointNotificationCallback",
                "UnregisterEndpointNotificationCallback",
            },
            names);
    }

    [Fact]
    public void IMMDeviceEnumerator_GetDevice_MatchesNativeSignature()
    {
        var type = NestedInterface("IMMDeviceEnumerator");
        var method = type.GetMethod("GetDevice");
        Assert.NotNull(method);
        var parameters = method!.GetParameters();
        Assert.Equal(2, parameters.Length);
        Assert.Equal(typeof(string), parameters[0].ParameterType);
        Assert.Equal("device", parameters[1].Name);
        Assert.True(parameters[1].IsOut);
    }

    [Fact]
    public void IMMNotificationClient_HasExpectedGuidAndMethodOrder()
    {
        var type = NestedInterface("IMMNotificationClient");
        var guid = type.GetCustomAttribute<GuidAttribute>();
        Assert.NotNull(guid);
        Assert.Equal("7991EEC9-7E89-4D85-8390-6C703CEC60C0", guid!.Value.ToUpperInvariant());

        var names = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name)
            .ToArray();
        Assert.Equal(
            new[]
            {
                "OnDeviceStateChanged",
                "OnDeviceAdded",
                "OnDeviceRemoved",
                "OnDefaultDeviceChanged",
                "OnPropertyValueChanged",
            },
            names);
    }

    [Fact]
    public void IAudioEndpointVolume_HasExpectedGuid()
    {
        var type = NestedInterface("IAudioEndpointVolume");
        var guid = type.GetCustomAttribute<GuidAttribute>();
        Assert.NotNull(guid);
        Assert.Equal("5CDF2C82-841E-4546-9722-0CF74078229A", guid!.Value.ToUpperInvariant());
    }

    [Fact]
    public void IAudioEndpointVolume_DeclaresMethodsInNativeVtableOrder()
    {
        var type = NestedInterface("IAudioEndpointVolume");
        var names = type.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(m => m.Name)
            .ToArray();
        Assert.Equal(
            new[]
            {
                "RegisterControlChangeNotify",
                "UnregisterControlChangeNotify",
                "GetChannelCount",
                "SetMasterVolumeLevel",
                "SetMasterVolumeLevelScalar",
                "GetMasterVolumeLevel",
                "GetMasterVolumeLevelScalar",
                "SetChannelVolumeLevel",
                "SetChannelVolumeLevelScalar",
                "GetChannelVolumeLevel",
                "GetChannelVolumeLevelScalar",
                "SetMute",
                "GetMute",
                "GetVolumeStepInfo",
                "VolumeStepUp",
                "VolumeStepDown",
                "QueryHardwareSupport",
                "GetVolumeRange",
            },
            names);
    }

    [Fact]
    public void IAudioEndpointVolume_StepMethods_MatchNativeSignatures()
    {
        var type = NestedInterface("IAudioEndpointVolume");

        var getMute = type.GetMethod("GetMute");
        Assert.NotNull(getMute);
        Assert.Equal(typeof(int).MakeByRefType(), getMute!.GetParameters()[0].ParameterType);

        var getStepInfo = type.GetMethod("GetVolumeStepInfo");
        Assert.NotNull(getStepInfo);
        var stepInfoParameters = getStepInfo!.GetParameters();
        Assert.Equal(2, stepInfoParameters.Length);
        Assert.Equal(typeof(uint).MakeByRefType(), stepInfoParameters[0].ParameterType);
        Assert.Equal(typeof(uint).MakeByRefType(), stepInfoParameters[1].ParameterType);

        var stepUp = type.GetMethod("VolumeStepUp");
        Assert.NotNull(stepUp);
        Assert.Single(stepUp!.GetParameters());
        Assert.Equal(typeof(Guid).MakeByRefType(), stepUp.GetParameters()[0].ParameterType);

        var stepDown = type.GetMethod("VolumeStepDown");
        Assert.NotNull(stepDown);
        Assert.Single(stepDown!.GetParameters());
        Assert.Equal(typeof(Guid).MakeByRefType(), stepDown.GetParameters()[0].ParameterType);
    }
}
