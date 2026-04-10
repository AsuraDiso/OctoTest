using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using Utils;

namespace Persistence
{
    public class PersistenceService : IPersistenceService
    {
        private const string CurrentVersion = "1.0";
        private readonly string _path;

        private readonly JsonSerializerSettings _settings;

        private SaveData _cache;
        private bool _isDirty;
        private Dictionary<string, JToken> Data => _cache.Data;

        public PersistenceService(string path = "", string fileName = "savefile.json")
        {
            _settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                ObjectCreationHandling = ObjectCreationHandling.Replace
            };
            
            var folder = Path.Combine(Application.persistentDataPath, path);
            
            if (!Directory.Exists(folder)) 
                Directory.CreateDirectory(folder);
            
            _path = Path.Combine(folder, fileName);

            Debug.Log($"Loaded data: {_path}");
            LoadAll();
        }

        public void Save<T>(string key, T obj)
        {
            try
            {
                Data[key] = JToken.FromObject(obj, JsonSerializer.Create(_settings));
                _isDirty = true;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Persistence] Serialization Error on {key}: {ex.Message}");
            }
        }

        public UniTask<bool> SaveAndWrite<T>(string key, T obj)
        {
            Save(key, obj);
            return SaveAll();
        }

        public T Get<T>(string key)
        {
            if (_cache == null)
                return default;

            if (!Data.TryGetValue(key, out var jToken))
                return default;

            try
            {
                return jToken.ToObject<T>(JsonSerializer.Create(_settings));
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Persistence] Deserialization Error on {key}: {ex.Message}");
                return default;
            }
        }

        public async UniTask<bool> SaveAll(CancellationToken token = default)
        {
            if (!_isDirty)
                return true;

            var json = _cache.ToJson(_settings);
            var tempPath = _path + ".tmp";
            /* Creating a temporary file to safely flush all updates.
               Only after successful write, it replaces the actual save file.
               This protects against unexpected failures such as power loss. */
            try
            {
                await File.WriteAllTextAsync(tempPath, json, token);

                if (File.Exists(_path))
                    File.Replace(tempPath, _path, null);
                else
                    File.Move(tempPath, _path);

                _isDirty = false;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Persistence] Save Error: {ex.Message}");
                return false;
            }
            finally
            {
                if (File.Exists(tempPath))
                    File.Delete(tempPath);
            }

            return true;
        }

        //Decided to make Loading not async to eliminate possible data mismatches 
        private bool LoadAll()
        {
            if (!File.Exists(_path))
            {
                _cache = new SaveData(CurrentVersion);
                return false;
            }

            try
            {
                var json = File.ReadAllText(_path);
                var loadData = json.FromJson<SaveData>(_settings);

                if (loadData.Version != CurrentVersion)
                    Debug.LogWarning($"[Persistence] Save version mismatch: {loadData.Version} -> {CurrentVersion}");
                //TODO: migrations, there is already Version Control, just not overengineering it for now.
                _cache = loadData;
            }
            catch (Exception ex)
            {
                Debug.LogError($"[Persistence] Load Error: {ex.Message}");
                return false;
            }
            finally
            {
                _cache ??= new SaveData(CurrentVersion);
            }

            return true;
        }
    }
}