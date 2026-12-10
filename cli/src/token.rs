use anyhow::{Context, Result};
use std::{env, fs, io::Write, path::PathBuf};

fn path() -> Result<PathBuf> {
    let home = env::var_os("HOME")
        .or_else(|| env::var_os("USERPROFILE"))
        .context("home directory not found.")?;
    Ok(PathBuf::from(home).join(".myapi_token"))
}
pub fn save(token: &str) -> Result<()> {
    let mut options = fs::OpenOptions::new();
    options.write(true).create(true).truncate(true);
    #[cfg(unix)]
    {
        use std::os::unix::fs::OpenOptionsExt;
        options.mode(0o600);
    }
    options.open(path()?)?.write_all(token.as_bytes())?;
    Ok(())
}

pub fn load() -> Option<String> {
    env::var("MYAPI_TOKEN").ok().or_else(|| {
        let text = fs::read_to_string(path().ok()?).ok()?;
        Some(text.trim().to_string())
    })
}

pub fn clear() -> Result<()> {
    let p = path()?;
    if p.exists() {
        fs::remove_file(p)?;
    }
    Ok(())
}