#!/bin/bash

# Rename files from *.received.png to *.verified.png

# Find and rename files
for file in *.received.png; do
    if [ -f "$file" ]; then
        # Extract the base name (everything before .received.png)
        base_name="${file%.received.png}"
        new_name="$base_name.verified.png"
        
        echo "Renaming: $file -> $new_name"
        mv "$file" "$new_name"
    fi
done

echo "Renaming complete!"