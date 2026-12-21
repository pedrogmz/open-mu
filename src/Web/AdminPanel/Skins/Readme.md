# Admin panel skins

A skin changes the look of the admin panel: shapes, spacing, shadows and colors.
It's independent of the color mode (light, dark or automatic), which every user
still selects in the theme menu of the top bar. A skin is expected to support
both color modes, e.g. with `[data-bs-theme="dark"]` selectors.

## Built-in skins

| Id | Description |
|---|---|
| `default` | The plain look of the panel. It loads no additional stylesheet. |
| `glass` | Glass panels, rounded shapes and soft shadows, based on design tokens (`wwwroot/skins/glass`). |

## Configuration

In the `appsettings.json` of the server:

```json
"AdminPanel": {
  "Skins": {
    "Default": "default",
    "AllowUserSelection": true,
    "Directory": "skins"
  }
}
```

* `Default`: the skin of users who didn't select one.
* `AllowUserSelection`: if `true`, every user can select another skin in the
  theme menu of the top bar. The selection is stored in a cookie of the browser.
* `Directory`: the directory with additional skins. A relative path is relative
  to the working directory of the server. In a container, mount a volume there.

## Adding a skin

Create a sub directory in the skins directory. Its name is the id of the skin
(lowercase letters, digits, `-` and `_`). Put a `skin.json` and the stylesheets
into it:

```
skins/
  kryon/
    skin.json
    skin.css
```

```json
{
  "name": "Kryon",
  "description": "Glass with golden accents",
  "author": "Kryon",
  "base": "glass",
  "stylesheets": [ "skin.css" ]
}
```

* `name`, `description`, `author`: shown to the users. Only `name` is used for now.
* `base` (optional): the id of another skin, whose stylesheets are loaded first.
  So a skin can just override some design tokens of the `glass` skin:

  ```css
  [data-bs-theme="light"] { --mu-color-primary: #9a6b12; }
  [data-bs-theme="dark"]  { --mu-color-primary: #f0c060; }
  ```

* `stylesheets` (optional, default `skin.css`): the stylesheets, relative to the
  directory of the skin. They are loaded after all other stylesheets of the panel.

A stylesheet may reference images and fonts of its directory with relative urls
(`.png`, `.jpg`, `.gif`, `.webp`, `.avif`, `.woff`, `.woff2`, `.ttf`, `.otf`).
They are served below `skins/<id>/`.

The directory is scanned again every few seconds, and a changed stylesheet gets a
new version in its url. So a skin can be added or edited without restarting the
server; reloading the page is enough. Invalid skins are skipped with a warning
in the log.

## Writing a skin

The active skin is rendered as `data-skin` attribute of the `html` element, and
only its stylesheets are loaded. Useful hooks:

* The Bootstrap 5.3 variables (`--bs-*`) and the variables of the panel
  (`--omu-*`, see `Web/Shared/wwwroot/css/theme.css`).
* The layout classes `.page`, `.sidebar`, `.main-header`, `.breadcrumb-bar` and
  `.content`.
* Scoped styles of the components (`*.razor.css`) have an additional attribute
  selector. To override them, prefix a selector with `:root`, as the `glass`
  skin does in its last section.
